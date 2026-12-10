using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.Vales.Common;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;

public sealed record PlaniSolicitud(
    string PlantaCode,
    string PeriodCode,
    DateTime FechaCierre,
    PlaniFiltro Filtro,
    string? Metodo,
    decimal? FactorColchon);

public sealed record PlaniResultadoCorrida(
    int CorridaId,
    string NumeroProceso,
    int ArticulosProcesados,
    int ArticulosConSugerencia,
    int LineasSugeridas,
    decimal ImporteTotalSugerido,
    int DuracionSegundos,
    string Mensaje);

/// <summary>
/// Motor de la corrida de planificación. Reemplaza al orquestador pln_sp_planificacion_compras y a los SP que
/// llamaba (sincroniza_parametros, inicializa_corrida, carga_consumo, calcula_demanda, calcula_lead_time,
/// calcula_punto_pedido, genera_sugerencia), con los mismos pasos pero en memoria:
///   1. Selecciona los artículos según el filtro y actualiza pln_articulo_param.
///   2. Carga el consumo mensual (vales de salida procesados, sin transferencias) y el historial de lead time.
///   3. Calcula cada artículo con <see cref="PlaniCalculator"/> y guarda pln_calculo y pln_sugerencia.
/// Debe ejecutarse dentro de una transacción (la abre el handler, que además toma el bloqueo por planta):
/// si algo falla no queda nada a medias, a diferencia del legacy, que confirmaba cada paso por separado.
/// </summary>
public static class PlaniMotor
{
    /// <summary>El lead time se calcula con las compras de los últimos 24 meses (legacy).</summary>
    private const int MesesHistorialCompras = 24;

    private sealed record ArticuloBase(
        string Code,
        string Name,
        string UnidadMedidaCode,
        string? IndDecimal,
        string SubFamiliaCode,
        string PlanCode,
        string TipoArticuloCode,
        AbcClass Abc,
        decimal LeadTimeDays,
        decimal MinStock,
        decimal MaxStock,
        string? ManufacturerCode);

    public static async Task<PlaniResultadoCorrida> EjecutarAsync(
        IUnitOfWork uow, PlaniSolicitud solicitud, CancellationToken ct)
    {
        var tx = uow.Logistica.Transacciones;
        var inicio = DateTime.UtcNow;
        var planta = solicitud.PlantaCode;
        var cierre = solicitud.FechaCierre.Date;

        var prm = await PlaniParametros.CargarAsync(uow, ct);
        var opciones = await PlaniOpciones.CargarAsync(uow, ct);
        var factor = solicitud.FactorColchon ?? prm.FactorColchonDefault;

        var metodoEfectivo = PlaniRules.NormalizeCsv(
            string.IsNullOrWhiteSpace(solicitud.Metodo) ? solicitud.Filtro.Metodo : solicitud.Metodo);

        // ---- 1. Artículos de la corrida -------------------------------------------------------------------
        var articulos = await SeleccionarArticulosAsync(uow, planta, solicitud.Filtro, metodoEfectivo, prm, ct);

        // ---- 2. Corrida (cabecera) ------------------------------------------------------------------------
        var procesosPrevios = await tx.PlaniCorridas.Query().AsNoTracking()
            .Where(c => c.PlantaCode == planta && c.PeriodCode == solicitud.PeriodCode)
            .Select(c => c.NumeroProceso)
            .ToListAsync(ct);

        var siguiente = procesosPrevios
            .Select(p => int.TryParse(p, out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;

        var corrida = new PlaniCorrida
        {
            PlantaCode = planta,
            PeriodCode = solicitud.PeriodCode,
            NumeroProceso = PlaniRules.FormatCorrelativo(siguiente),
            FechaCierre = cierre,
            FactorColchon = factor,
            MesesHistoria = prm.MesesHistoria,
            NumComprasLeadTime = prm.NumComprasLeadTime,
            Politica = prm.Politica,
            Estado = EstadoPlaniCorrida.EnProceso,
            FechaInicio = inicio,
            FiltroId = solicitud.Filtro.Id,
            FiltroNombre = solicitud.Filtro.Nombre,
            FiltroMetodo = metodoEfectivo,
            Observacion = "Filtro: " + solicitud.Filtro.Nombre
        };

        // ---- 3. Datos de origen ---------------------------------------------------------------------------
        var codigos = articulos.Select(a => a.Code).ToHashSet(StringComparer.Ordinal);

        var stockPlanta = await uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
            .Where(s => s.PlantaCode == planta)
            .Select(s => new { s.ArticuloCode, s.Quantity, s.MinStock, s.MaxStock, Precio = s.AverageCost ?? s.UnitCost })
            .ToDictionaryAsync(s => s.ArticuloCode, ct);

        // En tránsito = lo pedido y aún no recibido de OC Aprobadas o parciales. En el legacy eran los estados 09 (Aprobado)
        // y 17 (Compra Parcial); Cepheus no tiene el 17: una OC con recepciones parciales queda en EntregaParcial.
        var transito = await tx.OrdenCompraDetalles.Query().AsNoTracking()
            .Where(d => d.PlantaCode == planta
                        && (d.OrdenCompra.Estado == EstadoOrdenCompra.Aprobado
                            || d.OrdenCompra.Estado == EstadoOrdenCompra.EntregaParcial))
            .GroupBy(d => d.ArticuloCode)
            .Select(g => new { Articulo = g.Key, Cantidad = g.Sum(d => d.CantidadArticulo - d.CantidadEntregada) })
            .ToDictionaryAsync(x => x.Articulo, x => x.Cantidad, ct);

        var consumoPlanta = await CargarConsumoAsync(uow, planta, cierre, prm.MesesHistoria, ct);
        var consumo = consumoPlanta.Where(x => codigos.Contains(x.Key))
            .ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);

        // ABC (versión 1): sobre todos los artículos activos de la planta con consumo, sin depender del filtro de la corrida.
        var abcCalculado = await ClasificarAbcAsync(uow, consumoPlanta, stockPlanta.ToDictionary(s => s.Key, s => s.Value.Precio), cierre, prm, ct);
        var compras = await CargarComprasAsync(uow, planta, cierre, prm.NumComprasLeadTime, codigos, ct);

        var proveedores = await uow.Logistica.Maestros.ArticuloProveedores.Query().AsNoTracking()
            .Where(x => x.PlantaCode == planta)
            .OrderByDescending(x => x.IsAgreement).ThenBy(x => x.ProveedorCode)
            .Select(x => new { x.ArticuloCode, x.ProveedorCode })
            .ToListAsync(ct);
        var proveedorPorArticulo = proveedores
            .GroupBy(x => x.ArticuloCode)
            .ToDictionary(g => g.Key, g => g.First().ProveedorCode);

        // ---- 4. Historiales de trabajo (se reemplazan por planta, como en el legacy) -----------------------
        await tx.PlaniConsumoHists.Query().Where(x => x.PlantaCode == planta).ExecuteDeleteAsync(ct);
        await tx.PlaniLeadTimeHists.Query().Where(x => x.PlantaCode == planta).ExecuteDeleteAsync(ct);

        foreach (var (articulo, porPeriodo) in consumo)
            foreach (var (periodo, cantidad) in porPeriodo)
                await tx.PlaniConsumoHists.AddAsync(new PlaniConsumoHist
                {
                    PlantaCode = planta,
                    ArticuloCode = articulo,
                    PeriodCode = periodo,
                    Consumo = cantidad
                }, ct);

        foreach (var c in compras.SelectMany(x => x.Value))
            await tx.PlaniLeadTimeHists.AddAsync(new PlaniLeadTimeHist
            {
                PlantaCode = planta,
                ArticuloCode = c.ArticuloCode,
                OrdenCompraCode = c.OrdenCompraCode,
                FechaCompra = c.FechaCompra,
                FechaPrimeraRecepcion = c.PrimeraRecepcion,
                FechaUltimaRecepcion = c.UltimaRecepcion,
                CantidadComprada = c.Comprada,
                CantidadRecibida = c.Recibida,
                DiasLeadTime = c.Dias,
                EntregaParcial = c.Recibida > 0 && c.Comprada > c.Recibida
            }, ct);

        // ---- 5. Parámetros por artículo + cálculo ---------------------------------------------------------
        var existentes = await tx.PlaniArticuloParams.Query()
            .Where(p => p.PlantaCode == planta)
            .ToDictionaryAsync(p => p.ArticuloCode, ct);

        var inicioVentana = cierre.AddMonths(-prm.MesesHistoria);
        var ahora = DateTime.UtcNow;
        var numeroOrden = 0;
        var disparos = 0;
        var importeTotal = 0m;

        foreach (var art in articulos.OrderBy(a => a.Code, StringComparer.Ordinal))
        {
            var metodo = System.Enum.TryParse<MetodoPlanificacion>(art.PlanCode?.Trim(), ignoreCase: true, out var m)
                ? m : (MetodoPlanificacion?)null;

            stockPlanta.TryGetValue(art.Code, out var stock);
            var precio = stock?.Precio ?? 0m;

            // Mínimo y máximo por planta (StockArticulos); si el artículo aún no tiene fila en la planta, los del maestro.
            var minimoBase = stock?.MinStock ?? art.MinStock;
            var maximoBase = stock?.MaxStock ?? art.MaxStock;

            // --- pln_articulo_param (MERGE del legacy)
            if (!existentes.TryGetValue(art.Code, out var param))
            {
                param = new PlaniArticuloParam { PlantaCode = planta, ArticuloCode = art.Code, IsActive = true };
                await tx.PlaniArticuloParams.AddAsync(param, ct);
                existentes[art.Code] = param;
            }

            consumo.TryGetValue(art.Code, out var porPeriodo);
            compras.TryGetValue(art.Code, out var comprasArticulo);
            var hayConsumo = porPeriodo is not null && porPeriodo.Count > 0;
            var hayCompra = comprasArticulo is not null && comprasArticulo.Any(c => c.FechaCompra >= inicioVentana);

            param.DescripcionArticulo = art.Name;
            param.UnidadCode = art.UnidadMedidaCode;
            param.SubFamiliaCode = art.SubFamiliaCode;
            param.Metodo = metodo;
            param.TipoArticuloCode = art.TipoArticuloCode;
            var abc = abcCalculado.TryGetValue(art.Code, out var abcArticulo) ? abcArticulo : art.Abc;
            param.Abc = abc;
            param.FabricanteCode = art.ManufacturerCode;
            param.LeadTimePactado = art.LeadTimeDays;
            param.StockMinimo = minimoBase;
            param.StockMaximo = maximoBase;
            param.PrecioPromedio = precio;
            param.Origen = hayConsumo && hayCompra ? "COMBINADO"
                : hayConsumo ? "CONSUMO"
                : hayCompra ? "COMPRA"
                : "SIN MOVIMIENTO";
            param.IsActive = true;
            param.ProveedorCode ??= proveedorPorArticulo.GetValueOrDefault(art.Code);

            // --- consumo y lead time
            var (prom3, prom12) = PlaniCalculator.PromediosConsumo(
                porPeriodo ?? new Dictionary<string, decimal>(), cierre);

            var dias = comprasArticulo?.Where(c => c.Dias.HasValue).Select(c => c.Dias!.Value).ToList() ?? new List<int>();
            var leadTimeReal = PlaniCalculator.LeadTimeReal(dias, prm.Politica);
            var desviacionLeadTime = PlaniCalculator.DesviacionLeadTime(dias);
            var desviacionConsumo = PlaniCalculator.DesviacionMensual(porPeriodo ?? new Dictionary<string, decimal>(), cierre);
            if (dias.Any(d => d > 0))
                param.LeadTimeReal = leadTimeReal;

            // --- cálculo
            var entrada = new PlaniArticuloEntrada(
                Metodo: metodo,
                Abc: abc,
                LeadTimePactado: art.LeadTimeDays,
                LeadTimeReal: leadTimeReal,
                Consumo3Meses: prom3,
                Consumo12Meses: prom12,
                DesviacionConsumoMensual: desviacionConsumo,
                DesviacionLeadTime: desviacionLeadTime,
                StockMinimoBase: minimoBase,
                StockMaximoBase: maximoBase,
                StockSeguridad: param.StockSeguridad ?? 0m,
                StockActual: stock?.Quantity ?? 0m,
                StockTransito: transito.GetValueOrDefault(art.Code),
                Precio: precio,
                // Legacy: ISNULL(IND_DECIMAL, 'N') = 'N' => sin decimales.
                PermiteDecimales: art.IndDecimal is not null
                                  && !string.Equals(art.IndDecimal.Trim(), "N", StringComparison.OrdinalIgnoreCase),
                LoteCompra: param.LoteCompra ?? 0m,
                MultiploCompra: param.MultiploCompra ?? 0m);

            var r = PlaniCalculator.Calcular(entrada, opciones, prm, factor);

            param.DesviacionConsumo = desviacionConsumo;
            param.ConsumoProm3 = prom3;
            param.ConsumoProm12 = prom12;
            param.ConsumoPromUsado = r.ConsumoPromedioUsado;
            param.PuntoPedido = r.PuntoPedido;
            param.StockMinimo = r.StockMinimo;
            param.StockMaximo = r.StockMaximo;

            corrida.Calculos.Add(new PlaniCalculo
            {
                ArticuloCode = art.Code,
                Metodo = metodo,
                Abc = abc,
                ConsumoPromedioUsado = r.ConsumoPromedioUsado,
                ConsumoDiario = r.ConsumoDiario,
                LeadTimeUsado = r.LeadTimeUsado,
                StockSeguridad = r.StockSeguridad,
                PuntoPedido = r.PuntoPedido,
                StockMinimo = r.StockMinimo,
                StockMaximo = r.StockMaximo,
                StockActual = entrada.StockActual,
                StockTransito = entrada.StockTransito,
                StockPrevisto = r.StockPrevisto,
                CantidadSugerida = r.CantidadSugerida,
                PrecioPromedio = precio,
                ValorSugerido = r.ValorSugerido,
                Motivo = r.Motivo,
                Disparo = r.Disparo
            });

            numeroOrden++;
            corrida.Sugerencias.Add(new PlaniSugerencia
            {
                NumeroOrden = PlaniRules.FormatCorrelativo(numeroOrden),
                ArticuloCode = art.Code,
                SubFamiliaCode = art.SubFamiliaCode,
                ProveedorCode = param.ProveedorCode,
                PlanificadorCode = param.PlanificadorCode,
                Metodo = metodo,
                Abc = abc,
                StockActual = entrada.StockActual,
                StockTransito = entrada.StockTransito,
                StockPrevisto = r.StockPrevisto,
                PuntoPedido = r.PuntoPedido,
                StockMinimo = r.StockMinimo,
                StockMaximo = r.StockMaximo,
                CantidadSugerida = r.CantidadSugerida,
                PrecioPromedio = precio,
                ValorSugerido = r.ValorSugerido,
                FechaGeneracion = ahora,
                FechaEntregaEstimada = ahora.AddDays((double)decimal.Truncate(r.LeadTimeUsado)),
                Estado = EstadoPlaniSugerencia.Pendiente,
                Motivo = r.Motivo
            });

            if (r.Disparo) disparos++;
            importeTotal += r.ValorSugerido;
        }

        // ---- 6. Cierre de la corrida ----------------------------------------------------------------------
        var fin = DateTime.UtcNow;
        var duracion = (int)Math.Round((fin - inicio).TotalSeconds);

        corrida.ArticulosProcesados = articulos.Count;
        corrida.ArticulosConSugerencia = disparos;
        corrida.LineasSugeridas = numeroOrden;
        corrida.ImporteTotalSugerido = importeTotal;
        corrida.FechaFin = fin;
        corrida.Estado = EstadoPlaniCorrida.Terminada;

        await tx.PlaniCorridas.AddAsync(corrida, ct);
        await uow.SaveChangesAsync(ct);

        var mensaje = $"PLANIFICACIÓN COMPLETA. Proceso: {corrida.NumeroProceso}. Método: {metodoEfectivo ?? PlaniRules.Todos}. " +
                      $"Artículos: {articulos.Count}. Con sugerencia: {disparos}. Duración: {duracion} seg.";

        await tx.PlaniLogs.AddAsync(new PlaniLog
        {
            PlantaCode = planta,
            CorridaId = corrida.Id,
            Origen = nameof(PlaniMotor),
            Tipo = "INFO",
            Mensaje = mensaje,
            Fecha = fin
        }, ct);
        await uow.SaveChangesAsync(ct);

        return new PlaniResultadoCorrida(
            corrida.Id, corrida.NumeroProceso, articulos.Count, disparos, numeroOrden, importeTotal, duracion, mensaje);
    }

    // ====================================================================================================
    // Selección de artículos (pln_sp_sincroniza_parametros)
    // ====================================================================================================
    private static async Task<List<ArticuloBase>> SeleccionarArticulosAsync(
        IUnitOfWork uow, string planta, PlaniFiltro f, string? metodoEfectivo, PlaniParametros prm, CancellationToken ct)
    {
        var q = uow.Logistica.Maestros.Articulos.Query().AsNoTracking().Where(a => a.IsActive);

        // Familias que nunca se planifican (legacy: la familia 50 estaba fija en el SP).
        if (prm.FamiliasExcluidas.Count > 0)
        {
            var fijas = prm.FamiliasExcluidas.ToList();
            q = q.Where(a => !fijas.Contains(a.SubFamilia.FamiliaCode));
        }

        var familias = PlaniRules.ParseCsv(f.Familia)?.ToList();
        if (familias is not null) q = q.Where(a => familias.Contains(a.SubFamilia.FamiliaCode));

        var subFamilias = PlaniRules.ParseCsv(f.SubFamilia)?.ToList();
        if (subFamilias is not null) q = q.Where(a => subFamilias.Contains(a.SubFamiliaCode));

        var familiasExcluir = PlaniRules.ParseCsv(f.FamiliaExcluir)?.ToList();
        if (familiasExcluir is not null) q = q.Where(a => !familiasExcluir.Contains(a.SubFamilia.FamiliaCode));

        var subFamiliasExcluir = PlaniRules.ParseCsv(f.SubFamiliaExcluir)?.ToList();
        if (subFamiliasExcluir is not null) q = q.Where(a => !subFamiliasExcluir.Contains(a.SubFamiliaCode));

        var metodos = PlaniRules.ParseCsv(metodoEfectivo)?.ToList();
        if (metodos is not null) q = q.Where(a => metodos.Contains(a.PlanCode));

        var abcs = PlaniRules.ParseCsv(f.Abc)?
            .Select(x => System.Enum.TryParse<AbcClass>(x, ignoreCase: true, out var abc) ? abc : (AbcClass?)null)
            .Where(x => x.HasValue).Select(x => x!.Value).ToList();
        if (abcs is not null) q = q.Where(a => abcs.Contains(a.AbcClass));

        var proveedores = PlaniRules.ParseCsv(f.Proveedor)?.ToList();
        if (proveedores is not null)
        {
            var deLaPlanta = uow.Logistica.Maestros.ArticuloProveedores.Query();
            q = q.Where(a => deLaPlanta.Any(x =>
                x.PlantaCode == planta && x.ArticuloCode == a.Code && proveedores.Contains(x.ProveedorCode)));
        }

        if (!string.IsNullOrWhiteSpace(f.ArticuloDesde))
        {
            var desde = f.ArticuloDesde.Trim();
            q = q.Where(a => string.Compare(a.Code, desde) >= 0);
        }

        if (!string.IsNullOrWhiteSpace(f.ArticuloHasta))
        {
            var hasta = f.ArticuloHasta.Trim();
            q = q.Where(a => string.Compare(a.Code, hasta) <= 0);
        }

        // Los indicadores ConConsumo / ConStock / ConCompra / TodosActivos del filtro no se aplican:
        // el legacy los dejó de usar a propósito (trae todo artículo activo que cumpla el filtro).

        return await q
            .Select(a => new ArticuloBase(
                a.Code,
                a.Name,
                a.UnidadMedidaCode,
                a.UnidadMedida.IndDecimal,
                a.SubFamiliaCode,
                a.PlanCode,
                a.TipoArticuloCode,
                a.AbcClass,
                a.LeadTimeDays,
                a.MinStock,
                a.MaxStock,
                a.ManufacturerCode))
            .ToListAsync(ct);
    }

    // ====================================================================================================
    // ABC (Logi_sp_Rpt_ABC_SIC)
    // ====================================================================================================
    private static async Task<Dictionary<string, AbcClass>> ClasificarAbcAsync(
        IUnitOfWork uow,
        Dictionary<string, Dictionary<string, decimal>> consumoPlanta,
        Dictionary<string, decimal> precios,
        DateTime cierre,
        PlaniParametros prm,
        CancellationToken ct)
    {
        var query = uow.Logistica.Maestros.Articulos.Query().AsNoTracking().Where(a => a.IsActive);
        if (prm.FamiliasExcluidas.Count > 0)
        {
            var fijas = prm.FamiliasExcluidas.ToList();
            query = query.Where(a => !fijas.Contains(a.SubFamilia.FamiliaCode));
        }

        var activos = (await query.Select(a => a.Code).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal);

        var valores = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var (articulo, porPeriodo) in consumoPlanta.Where(x => activos.Contains(x.Key)))
        {
            var cantidad12 = PlaniCalculator.PromediosConsumo(porPeriodo, cierre).Promedio12 * 12m;
            if (cantidad12 <= 0m) continue;

            valores[articulo] = cantidad12 * precios.GetValueOrDefault(articulo);
        }

        return PlaniCalculator.ClasificarAbc(valores, prm.AbcCorteA, prm.AbcCorteB);
    }

    // ====================================================================================================
    // Consumo mensual (pln_sp_carga_consumo)
    // ====================================================================================================
    private static async Task<Dictionary<string, Dictionary<string, decimal>>> CargarConsumoAsync(
        IUnitOfWork uow, string planta, DateTime cierre, int mesesHistoria, CancellationToken ct)
    {
        var desde = cierre.AddMonths(-mesesHistoria);
        var hasta = cierre.AddDays(1);

        var filas = await uow.Logistica.Transacciones.ValeDetalles.Query().AsNoTracking()
            .Where(d => d.PlantaCode == planta
                        && d.Estado == EstadoValeDetalle.Procesado
                        && d.Vale.TipoValeCode != ValeRules.TipoValeTransferencia
                        && d.Vale.FechaEntrega >= desde
                        && d.Vale.FechaEntrega < hasta)
            .GroupBy(d => new { d.ArticuloCode, Anio = d.Vale.FechaEntrega.Year, Mes = d.Vale.FechaEntrega.Month })
            .Select(g => new { g.Key.ArticuloCode, g.Key.Anio, g.Key.Mes, Cantidad = g.Sum(d => d.Cantidad) })
            .ToListAsync(ct);

        var resultado = new Dictionary<string, Dictionary<string, decimal>>(StringComparer.Ordinal);
        foreach (var fila in filas)
        {
            if (!resultado.TryGetValue(fila.ArticuloCode, out var porPeriodo))
                resultado[fila.ArticuloCode] = porPeriodo = new Dictionary<string, decimal>(StringComparer.Ordinal);

            var periodo = $"{fila.Anio:0000}{fila.Mes:00}";
            porPeriodo[periodo] = porPeriodo.GetValueOrDefault(periodo) + fila.Cantidad;
        }

        return resultado;
    }

    // ====================================================================================================
    // Historial de compras / lead time (pln_sp_calcula_lead_time)
    // ====================================================================================================
    private sealed record CompraHist(
        string ArticuloCode,
        string OrdenCompraCode,
        DateTime FechaCompra,
        decimal Comprada,
        decimal Recibida,
        DateTime? PrimeraRecepcion,
        DateTime? UltimaRecepcion,
        int? Dias);

    private static async Task<Dictionary<string, List<CompraHist>>> CargarComprasAsync(
        IUnitOfWork uow, string planta, DateTime cierre, int numCompras, HashSet<string> articulos, CancellationToken ct)
    {
        var tx = uow.Logistica.Transacciones;
        var desde = cierre.AddMonths(-MesesHistorialCompras);

        // Compras cerradas de los últimos 24 meses. La fecha de compra es la de emisión de la OC (legacy Fecha_Pro = CreatedAt).
        // Ojo: el legacy tomaba Fecha_Ent, que es la fecha prometida de entrega (así la llaman sus SP de indicadores).
        var ordenes = await tx.OrdenCompraDetalles.Query().AsNoTracking()
            .Where(d => d.PlantaCode == planta
                        && d.OrdenCompra.Estado == EstadoOrdenCompra.Cerrado
                        && d.OrdenCompra.CreatedAt >= desde
                        && d.OrdenCompra.CreatedAt < cierre)
            .Select(d => new
            {
                d.ArticuloCode,
                OrdenCompraCode = d.OrdenCompraCode,
                Fecha = d.OrdenCompra.CreatedAt,
                d.CantidadArticulo
            })
            .ToListAsync(ct);

        // Recepciones procesadas contra esas órdenes (Nota de Ingreso procesada con orden de compra).
        var recepciones = await tx.NotaIngresoDetalles.Query().AsNoTracking()
            .Where(d => d.PlantaCode == planta
                        && d.NotaIngreso.Estado == EstadoNotaIngreso.Procesado
                        && d.NotaIngreso.OrdenCompraCode != null
                        && d.NotaIngreso.FechaRecepcion >= desde)
            .Select(d => new
            {
                OrdenCompraCode = d.NotaIngreso.OrdenCompraCode!,
                d.ArticuloCode,
                Fecha = d.NotaIngreso.FechaRecepcion,
                d.Cantidad
            })
            .ToListAsync(ct);

        var recepcionesPorClave = recepciones
            .GroupBy(r => (r.OrdenCompraCode, r.ArticuloCode))
            .ToDictionary(g => g.Key, g => g.ToList());

        var resultado = new Dictionary<string, List<CompraHist>>(StringComparer.Ordinal);

        foreach (var grupo in ordenes.Where(o => articulos.Contains(o.ArticuloCode)).GroupBy(o => o.ArticuloCode))
        {
            // Las últimas N compras del artículo (legacy: ROW_NUMBER por artículo, fecha descendente).
            var ultimas = grupo.OrderByDescending(o => o.Fecha).Take(numCompras);
            var lista = new List<CompraHist>();

            foreach (var o in ultimas)
            {
                recepcionesPorClave.TryGetValue((o.OrdenCompraCode, o.ArticuloCode), out var recibidas);

                DateTime? primera = recibidas is { Count: > 0 } ? recibidas.Min(r => r.Fecha) : null;
                DateTime? ultima = recibidas is { Count: > 0 } ? recibidas.Max(r => r.Fecha) : null;
                var recibida = recibidas?.Sum(r => r.Cantidad) ?? 0m;

                // DATEDIFF(day) del legacy cuenta cambios de fecha, no horas.
                int? dias = ultima.HasValue ? (int)(ultima.Value.Date - o.Fecha.Date).TotalDays : null;

                lista.Add(new CompraHist(
                    o.ArticuloCode, o.OrdenCompraCode, o.Fecha, o.CantidadArticulo, recibida, primera, ultima, dias));
            }

            resultado[grupo.Key] = lista;
        }

        return resultado;
    }
}
