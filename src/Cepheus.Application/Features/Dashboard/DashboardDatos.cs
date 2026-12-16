using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Mantenimiento.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>
/// Consultas que comparten varios tableros. Todas son de solo lectura, traen únicamente las columnas necesarias y
/// agrupan en memoria (volumen: 13 meses de documentos de los almacenes del usuario).
/// </summary>
public static class DashboardDatos
{
    public static readonly EstadoPedido[] PedidoCerrados = { EstadoPedido.Cerrado, EstadoPedido.Anulado };
    public const string ComprobanteNotaCredito = "07";

    public sealed record Compra(DateTime Fecha, decimal Soles, string ProveedorCode, string ProveedorNombre, bool EsServicio);

    /// <summary>
    /// Compras recibidas, netas de IGV y en soles: notas de ingreso y órdenes de servicio procesadas por fecha de recepción
    /// (mismo criterio que el reporte de Compras). Las notas de crédito restan.
    /// </summary>
    public static async Task<List<Compra>> ComprasAsync(DashboardContext c, DateTime desde, DateTime hastaExcl, CancellationToken ct)
    {
        var ni = await c.Uow.Logistica.Transacciones.NotaIngresos.Query().AsNoTracking()
            .Where(n => c.Plantas.Contains(n.PlantaCode) && n.Estado == EstadoNotaIngreso.Procesado
                        && n.FechaRecepcion >= desde && n.FechaRecepcion < hastaExcl)
            .Select(n => new
            {
                n.FechaRecepcion, n.Total, n.MonedaCode, n.TipoCambio, n.ComprobantePagoCode,
                n.ProveedorCode, Nombre = n.Proveedor.LegalName
            }).ToListAsync(ct);

        var os = await c.Uow.Logistica.Transacciones.OrdenesServicio.Query().AsNoTracking()
            .Where(o => c.Plantas.Contains(o.PlantaCode) && o.Estado == EstadoOrdenServicio.Procesado
                        && o.FechaRecepcion >= desde && o.FechaRecepcion < hastaExcl)
            .Select(o => new
            {
                o.FechaRecepcion, o.Total, o.MonedaCode, o.TipoCambio,
                o.ProveedorCode, Nombre = o.Proveedor.LegalName
            }).ToListAsync(ct);

        var lista = new List<Compra>(ni.Count + os.Count);
        lista.AddRange(ni.Select(n => new Compra(
            n.FechaRecepcion,
            DashboardContext.ASoles(n.Total, n.MonedaCode, n.TipoCambio) * (n.ComprobantePagoCode == ComprobanteNotaCredito ? -1m : 1m),
            n.ProveedorCode, n.Nombre, false)));
        lista.AddRange(os.Select(o => new Compra(
            o.FechaRecepcion, DashboardContext.ASoles(o.Total, o.MonedaCode, o.TipoCambio),
            o.ProveedorCode, o.Nombre, true)));
        return lista;
    }

    public sealed record PedidoAbierto(DateTime Creado, decimal Neto, EstadoPedido Estado);

    /// <summary>Pedidos que siguen sin cerrarse ni anularse (foto de hoy).</summary>
    public static Task<List<PedidoAbierto>> PedidosAbiertosAsync(DashboardContext c, CancellationToken ct)
        => c.Uow.Logistica.Transacciones.Pedidos.Query().AsNoTracking()
            .Where(p => c.Plantas.Contains(p.PlantaCode) && !PedidoCerrados.Contains(p.EstadoPedido))
            .Select(p => new PedidoAbierto(p.CreatedAt, p.NetoPedido, p.EstadoPedido))
            .ToListAsync(ct);

    public static readonly EstadoOrdenTrabajo[] OtAbiertas =
        { EstadoOrdenTrabajo.Pendiente, EstadoOrdenTrabajo.EsperaAprobacion, EstadoOrdenTrabajo.Aprobada, EstadoOrdenTrabajo.EnProceso };

    public sealed record OtFila(DateTime FechaProceso, DateTime? FechaTermino, EstadoOrdenTrabajo Estado);

    /// <summary>
    /// OT que estuvieron abiertas en algún momento desde el inicio de la ventana: las no concluidas y las concluidas
    /// después de esa fecha. Alcanza para contar «abiertas al cierre de cada mes».
    /// </summary>
    public static Task<List<OtFila>> OtVentanaAsync(DashboardContext c, CancellationToken ct)
    {
        var ini = c.Inicio13;
        var fin = c.FinExcl;
        return c.Uow.Mantenimiento.Transacciones.OrdenesTrabajo.Query().AsNoTracking()
            .Where(o => c.Plantas.Contains(o.PlantaCode) && o.FechaProceso < fin
                        && (o.Estado != EstadoOrdenTrabajo.Concluida || o.FechaTermino == null || o.FechaTermino >= ini))
            .Select(o => new OtFila(o.FechaProceso, o.FechaTermino, o.Estado))
            .ToListAsync(ct);
    }

    /// <summary>OT abiertas al cierre del día anterior a <paramref name="corteExcl"/>.</summary>
    public static int OtAbiertasAl(IEnumerable<OtFila> ots, DateTime corteExcl)
        => ots.Count(o => o.FechaProceso < corteExcl
                          && !(o.Estado == EstadoOrdenTrabajo.Concluida && o.FechaTermino != null && o.FechaTermino < corteExcl));

    public sealed record CostoOt(string PlantaCode, string OtCode, DateTime Fecha, decimal Materiales, decimal ManoObra);

    /// <summary>Costo de mantenimiento en soles: materiales y mano de obra cargados a las OT, por fecha de proceso.</summary>
    public static async Task<List<CostoOt>> CostosOtAsync(DashboardContext c, DateTime desde, DateTime hastaExcl, CancellationToken ct)
    {
        var mat = await c.Uow.Mantenimiento.Transacciones.OTRMateriales.Query().AsNoTracking()
            .Where(m => c.Plantas.Contains(m.PlantaCode) && m.FechaProceso >= desde && m.FechaProceso < hastaExcl)
            .Select(m => new { m.PlantaCode, m.OrdenTrabajoCode, m.FechaProceso, m.CostoTotal }).ToListAsync(ct);
        var mo = await c.Uow.Mantenimiento.Transacciones.OTResponsables.Query().AsNoTracking()
            .Where(m => c.Plantas.Contains(m.PlantaCode) && m.FechaProceso >= desde && m.FechaProceso < hastaExcl)
            .Select(m => new { m.PlantaCode, m.OrdenTrabajoCode, m.FechaProceso, m.CostoTotal }).ToListAsync(ct);

        var lista = new List<CostoOt>(mat.Count + mo.Count);
        lista.AddRange(mat.Select(m => new CostoOt(m.PlantaCode, m.OrdenTrabajoCode, m.FechaProceso, m.CostoTotal, 0m)));
        lista.AddRange(mo.Select(m => new CostoOt(m.PlantaCode, m.OrdenTrabajoCode, m.FechaProceso, 0m, m.CostoTotal)));
        return lista;
    }

    /// <summary>
    /// Disponibilidad (%) por mes = 1 − horas de parada ÷ (unidades que reportaron horómetro × horas del mes).
    /// Devuelve también las horas de parada por mes.
    /// </summary>
    public static async Task<(Dictionary<int, decimal> Disponibilidad, Dictionary<int, decimal> HorasParada)> DisponibilidadAsync(
        DashboardContext c, CancellationToken ct)
    {
        var ini = c.Inicio13;
        var fin = c.FinExcl;
        var paradas = await c.Uow.Mantenimiento.Transacciones.UnidadesParada.Query().AsNoTracking()
            .Where(p => c.Plantas.Contains(p.PlantaAfectadaCode) && p.Fecha >= ini && p.Fecha < fin && p.Estado != EstadoEquipo.Operativo)
            .Select(p => new { p.Fecha, p.Horas, p.SubCentroCostoCode }).ToListAsync(ct);
        var unidades = await c.Uow.Mantenimiento.Transacciones.UnidadesHorometro.Query().AsNoTracking()
            .Where(h => c.Plantas.Contains(h.PlantaAfectadaCode) && h.Fecha >= ini && h.Fecha < fin)
            .Select(h => new { h.Fecha, h.SubCentroCostoCode }).Distinct().ToListAsync(ct);

        var horas = DashboardContext.PorMes(paradas, p => p.Fecha, p => p.Horas);
        // Unidades del mes = las que reportaron horómetro más las que tuvieron parada (si no, las horas de parada
        // podrían superar la capacidad y la disponibilidad saldría 0 %).
        var nUnidades = unidades.Select(u => new { u.Fecha, u.SubCentroCostoCode })
            .Concat(paradas.Select(p => new { p.Fecha, p.SubCentroCostoCode }))
            .GroupBy(u => DashboardContext.Idx(u.Fecha))
            .ToDictionary(g => g.Key, g => g.Select(u => u.SubCentroCostoCode).Distinct().Count());

        var disp = new Dictionary<int, decimal>();
        for (var m = ini; m < fin; m = m.AddMonths(1))
        {
            var k = DashboardContext.Idx(m);
            var capacidad = nUnidades.GetValueOrDefault(k) * (decimal)DateTime.DaysInMonth(m.Year, m.Month) * 24m;
            if (capacidad <= 0m) continue; // sin horómetro registrado: no hay base para calcular
            var pct = 100m * (1m - horas.GetValueOrDefault(k) / capacidad);
            disp[k] = DashboardContext.Redondear(Math.Min(100m, Math.Max(0m, pct)));
        }
        return (disp, horas);
    }

    /// <summary>
    /// Valor del inventario al cierre de cada mes (cantidad × costo promedio del saldo mensual) en la moneda del tablero.
    /// El mes en curso, si aún no tiene cierre, se valoriza con el stock actual.
    /// </summary>
    public static async Task<Dictionary<int, decimal>> InventarioPorMesAsync(DashboardContext c, CancellationToken ct)
    {
        var desdeP = c.Inicio13.ToString("yyyyMM");
        var hastaP = c.Mes.ToString("yyyyMM");
        var saldos = await c.Uow.Logistica.Transacciones.SaldosMensualesArticulo.Query().AsNoTracking()
            .Where(s => c.Plantas.Contains(s.PlantaCode)
                        && string.Compare(s.PeriodCode, desdeP) >= 0 && string.Compare(s.PeriodCode, hastaP) <= 0)
            .GroupBy(s => s.PeriodCode)
            .Select(g => new { Periodo = g.Key, Valor = g.Sum(x => x.Quantity * x.AverageCost) })
            .ToListAsync(ct);
        var res = new Dictionary<int, decimal>();
        foreach (var s in saldos)
        {
            if (s.Periodo.Length != 6 || !int.TryParse(s.Periodo[..4], out var y) || !int.TryParse(s.Periodo[4..], out var m)) continue;
            res[y * 12 + m] = c.Conv(s.Valor, new DateTime(y, m, 1).AddMonths(1).AddDays(-1));
        }
        var k = DashboardContext.Idx(c.Mes);
        if (!res.ContainsKey(k) && c.Mes == new DateTime(c.Hoy.Year, c.Hoy.Month, 1))
        {
            var actual = await c.Uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
                .Where(s => c.Plantas.Contains(s.PlantaCode))
                .SumAsync(s => (decimal?)(s.Quantity * (s.AverageCost ?? s.UnitCost)), ct) ?? 0m;
            res[k] = c.Conv(actual, c.Hoy);
        }
        return res;
    }

    public static string NombreTrabajador(string? paterno, string? materno, string? nombres)
        => string.Join(" ", new[] { paterno, materno, nombres }.Where(s => !string.IsNullOrWhiteSpace(s)));
}
