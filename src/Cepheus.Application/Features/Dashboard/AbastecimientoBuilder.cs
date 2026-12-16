using Cepheus.Domain.Logistica.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>Abastecimiento: gasto, ciclo pedido → aprobación → compra → ingreso, cumplimiento de entrega y atrasos.</summary>
public static class AbastecimientoBuilder
{
    private static readonly EstadoOrdenCompra[] OcEntregables =
        { EstadoOrdenCompra.Aprobado, EstadoOrdenCompra.EntregaParcial };

    public static async Task<DashboardResponse> ConstruirAsync(DashboardContext c, CancellationToken ct)
    {
        var mesAnt = c.Mes.AddMonths(-1);

        // ---------- Gasto (compras recibidas)
        var compras = await DashboardDatos.ComprasAsync(c, c.Inicio13, c.FinExcl, ct);
        var totalMes = DashboardContext.PorMes(compras, x => x.Fecha, x => c.Conv(x.Soles, x.Fecha));
        var materialesMes = DashboardContext.PorMes(compras.Where(x => !x.EsServicio), x => x.Fecha, x => c.Conv(x.Soles, x.Fecha));
        var serviciosMes = DashboardContext.PorMes(compras.Where(x => x.EsServicio), x => x.Fecha, x => c.Conv(x.Soles, x.Fecha));

        var delMes = compras.Where(x => x.Fecha >= c.Mes && x.Fecha < c.FinExcl).ToList();
        var totalDelMes = delMes.Sum(x => c.Conv(x.Soles, x.Fecha));
        var topProv = delMes.GroupBy(x => new { x.ProveedorCode, x.ProveedorNombre })
            .Select(g => new { g.Key.ProveedorCode, g.Key.ProveedorNombre, Monto = g.Sum(x => c.Conv(x.Soles, x.Fecha)), Docs = g.Count() })
            .OrderByDescending(x => x.Monto).Take(10)
            .Select(x => new object?[]
            {
                x.ProveedorCode, x.ProveedorNombre, DashboardContext.Redondear(x.Monto), x.Docs,
                totalDelMes > 0 ? DashboardContext.Redondear(100m * x.Monto / totalDelMes) : 0m
            }).ToList();

        // ---------- Pedidos abiertos por antigüedad (foto de hoy)
        var abiertos = await DashboardDatos.PedidosAbiertosAsync(c, ct);
        int Dias(DateTime d) => (int)(c.Hoy - d.Date).TotalDays;
        var b1 = abiertos.Where(p => Dias(p.Creado) <= 7).ToList();
        var b2 = abiertos.Where(p => Dias(p.Creado) is > 7 and <= 30).ToList();
        var b3 = abiertos.Where(p => Dias(p.Creado) > 30).ToList();

        // ---------- Ciclo de abastecimiento (días): aprobación, compra y recepción
        var cicloIni = mesAnt;
        var pedidosCiclo = await c.Uow.Logistica.Transacciones.Pedidos.Query().AsNoTracking()
            .Where(p => c.Plantas.Contains(p.PlantaCode) && p.EstadoPedido != EstadoPedido.Anulado
                        && ((p.FechaAprobacion != null && p.FechaAprobacion >= cicloIni && p.FechaAprobacion < c.FinExcl)
                            || (p.FechaCompra != null && p.FechaCompra >= cicloIni && p.FechaCompra < c.FinExcl)))
            .Select(p => new { p.Code, p.CreatedAt, p.FechaAprobacion, p.FechaCompra, p.AprobadoPor }).ToListAsync(ct);

        double? Prom(IEnumerable<double> v) { var l = v.ToList(); return l.Count == 0 ? null : l.Average(); }
        bool EnMes(DateTime? d, DateTime mes) => d.HasValue && d.Value >= mes && d.Value < mes.AddMonths(1);

        double? Aprob(DateTime mes) => Prom(pedidosCiclo.Where(p => EnMes(p.FechaAprobacion, mes))
            .Select(p => (p.FechaAprobacion!.Value - p.CreatedAt).TotalDays).Select(d => Math.Max(0, d)));
        double? Compra(DateTime mes) => Prom(pedidosCiclo.Where(p => p.FechaAprobacion != null && EnMes(p.FechaCompra, mes))
            .Select(p => (p.FechaCompra!.Value - p.FechaAprobacion!.Value).TotalDays).Select(d => Math.Max(0, d)));

        var recep = await c.Uow.Logistica.Transacciones.NotaIngresoDetalles.Query().AsNoTracking()
            .Where(d => c.Plantas.Contains(d.PlantaCode) && d.PedidoCode != null
                        && d.NotaIngreso.Estado == EstadoNotaIngreso.Procesado
                        && d.NotaIngreso.FechaRecepcion >= cicloIni && d.NotaIngreso.FechaRecepcion < c.FinExcl
                        && d.Pedido != null && d.Pedido.FechaCompra != null)
            .Select(d => new { d.PlantaCode, d.PedidoCode, Recepcion = d.NotaIngreso.FechaRecepcion, Compra = d.Pedido!.FechaCompra!.Value })
            .ToListAsync(ct);
        var recepPorPedido = recep.GroupBy(r => new { r.PlantaCode, r.PedidoCode })
            .Select(g => new { Recepcion = g.Min(x => x.Recepcion), Compra = g.First().Compra }).ToList();
        double? Recepcion(DateTime mes) => Prom(recepPorPedido.Where(r => EnMes(r.Recepcion, mes))
            .Select(r => Math.Max(0, (r.Recepcion - r.Compra).TotalDays)));

        decimal? Ciclo(DateTime mes)
        {
            var a = Aprob(mes); var b = Compra(mes); var r = Recepcion(mes);
            if (a is null && b is null && r is null) return null;
            return DashboardContext.Redondear((decimal)((a ?? 0) + (b ?? 0) + (r ?? 0)));
        }
        decimal D(double? v) => v is null ? 0m : DashboardContext.Redondear((decimal)v.Value);

        // ---------- Tiempo de aprobación por aprobador (mes elegido)
        var porAprobador = pedidosCiclo.Where(p => EnMes(p.FechaAprobacion, c.Mes) && !string.IsNullOrWhiteSpace(p.AprobadoPor))
            .GroupBy(p => p.AprobadoPor!)
            .Select(g => new object?[]
            {
                g.Key, g.Count(),
                DashboardContext.Redondear((decimal)g.Average(p => Math.Max(0, (p.FechaAprobacion!.Value - p.CreatedAt).TotalDays)))
            }).OrderByDescending(f => (decimal)f[2]!).ToList();

        // ---------- Órdenes de compra: cumplimiento de entrega y vencidas
        decimal? Cumplimiento(DateTime mes, IReadOnlyList<(decimal Cant, decimal Ent)> filas)
        {
            var cant = filas.Sum(f => f.Cant);
            return cant <= 0 ? null : DashboardContext.Redondear(100m * Math.Min(1m, filas.Sum(f => f.Ent) / cant));
        }
        var detalleOc = await c.Uow.Logistica.Transacciones.OrdenCompraDetalles.Query().AsNoTracking()
            .Where(d => c.Plantas.Contains(d.PlantaCode)
                        && d.OrdenCompra.FechaEntrega >= c.Mes.AddMonths(-12) && d.OrdenCompra.FechaEntrega < c.FinExcl
                        && (d.OrdenCompra.Estado == EstadoOrdenCompra.Aprobado || d.OrdenCompra.Estado == EstadoOrdenCompra.EntregaParcial
                            || d.OrdenCompra.Estado == EstadoOrdenCompra.Cerrado))
            .Select(d => new { d.OrdenCompra.FechaEntrega, d.CantidadArticulo, d.CantidadEntregada }).ToListAsync(ct);
        (decimal, decimal)[] FilasMes(DateTime mes) => detalleOc
            .Where(d => d.FechaEntrega >= mes && d.FechaEntrega < mes.AddMonths(1))
            .Select(d => (d.CantidadArticulo, d.CantidadEntregada)).ToArray();
        var cumpMes = Cumplimiento(c.Mes, FilasMes(c.Mes));
        var cumpAnt = Cumplimiento(mesAnt, FilasMes(mesAnt));
        var cumpAnio = Cumplimiento(c.Mes.AddMonths(-12), FilasMes(c.Mes.AddMonths(-12)));

        var ocVencidasTotal = await c.Uow.Logistica.Transacciones.OrdenesCompra.Query().AsNoTracking()
            .CountAsync(o => c.Plantas.Contains(o.PlantaCode) && OcEntregables.Contains(o.Estado) && o.FechaEntrega < c.Hoy, ct);
        var ocVencidas = await c.Uow.Logistica.Transacciones.OrdenesCompra.Query().AsNoTracking()
            .Where(o => c.Plantas.Contains(o.PlantaCode) && OcEntregables.Contains(o.Estado) && o.FechaEntrega < c.Hoy)
            .OrderBy(o => o.FechaEntrega).Take(15)
            .Select(o => new { o.PlantaCode, o.Code, o.ProveedorCode, Proveedor = o.Proveedor.LegalName, o.FechaEntrega, o.MonedaCode })
            .ToListAsync(ct);
        var codigos = ocVencidas.Select(o => o.Code).Distinct().ToList();
        var saldos = new Dictionary<(string Planta, string Oc), decimal>();
        if (codigos.Count > 0)
        {
            var det = await c.Uow.Logistica.Transacciones.OrdenCompraDetalles.Query().AsNoTracking()
                .Where(d => c.Plantas.Contains(d.PlantaCode) && codigos.Contains(d.OrdenCompraCode))
                .Select(d => new { d.PlantaCode, d.OrdenCompraCode, d.CantidadArticulo, d.CantidadEntregada, d.PrecioArticulo })
                .ToListAsync(ct);
            foreach (var g in det.GroupBy(d => (d.PlantaCode, d.OrdenCompraCode)))
                saldos[(g.Key.PlantaCode, g.Key.OrdenCompraCode)] =
                    g.Sum(d => Math.Max(0m, d.CantidadArticulo - d.CantidadEntregada) * d.PrecioArticulo);
        }
        var filasVencidas = ocVencidas.Select(o =>
        {
            var saldoDoc = saldos.GetValueOrDefault((o.PlantaCode, o.Code));
            var soles = DashboardContext.ASoles(saldoDoc, o.MonedaCode, c.Tc(c.Hoy));
            return new object?[]
            {
                o.PlantaCode, o.Code, o.Proveedor, o.FechaEntrega, (int)(c.Hoy - o.FechaEntrega.Date).TotalDays,
                DashboardContext.Redondear(c.Conv(soles, c.Hoy))
            };
        }).ToList();

        // ---------- OC emitidas por tipo de compra (mes elegido, neto)
        var porTipo = (await c.Uow.Logistica.Transacciones.OrdenesCompra.Query().AsNoTracking()
                .Where(o => c.Plantas.Contains(o.PlantaCode) && o.Estado != EstadoOrdenCompra.Anulado
                            && o.FechaEntrega >= c.Mes && o.FechaEntrega < c.FinExcl)
                .Select(o => new { Tipo = o.TipoCompra.Name, o.NetoCompra, o.MonedaCode, o.FechaEntrega }).ToListAsync(ct))
            .GroupBy(o => o.Tipo)
            .Select(g => new object?[]
            {
                g.Key, g.Count(),
                DashboardContext.Redondear(g.Sum(o => c.Conv(DashboardContext.ASoles(o.NetoCompra, o.MonedaCode, c.Tc(o.FechaEntrega)), o.FechaEntrega)))
            }).OrderByDescending(f => (decimal)f[2]!).ToList();

        var cicloM = Ciclo(c.Mes); var cicloA = Ciclo(mesAnt);
        var kpis = new List<DashKpi>
        {
            c.Kpi("compras", "Compras recibidas del mes", totalMes, "money", nota: "Neto de IGV: notas de ingreso y órdenes de servicio procesadas."),
            new("ciclo", "Ciclo de abastecimiento (días)", cicloM ?? 0m, cicloA, null, "days", true,
                "Aprobación + compra + recepción, promedio de los pedidos del mes."),
            new("cumplimiento", "Cumplimiento de entrega", cumpMes ?? 0m, cumpAnt, cumpAnio, "pct", false,
                "Cantidad recibida ÷ cantidad pedida de las OC con fecha de entrega en el mes."),
            new("oc-vencidas", "OC vencidas sin recibir", ocVencidasTotal, null, null, "int", true, "Aprobadas o con entrega parcial y fecha de entrega pasada. Foto de hoy."),
            new("pedidos", "Pedidos pendientes de atender", abiertos.Count, null, null, "int", true, "No cerrados ni anulados. Foto de hoy."),
            new("pedidos-30", "Pedidos con más de 30 días", b3.Count, null, null, "int", true, "Antigüedad desde que se creó el pedido."),
        };

        var etq = c.Meses12.Select(DashboardContext.Etiqueta).ToList();
        var graficos = new List<DashGrafico>
        {
            new("gasto", "Compras recibidas por mes", "apiladas", etq,
                new[] { new DashSerie("Materiales", c.Serie12(materialesMes)), new DashSerie("Servicios", c.Serie12(serviciosMes)) }, "money"),
            new("ciclo", "Ciclo de abastecimiento por etapa (días)", "barras",
                new[] { "Aprobación", "Compra", "Recepción" },
                new[]
                {
                    new DashSerie(DashboardContext.Etiqueta(mesAnt), new[] { D(Aprob(mesAnt)), D(Compra(mesAnt)), D(Recepcion(mesAnt)) }),
                    new DashSerie(DashboardContext.Etiqueta(c.Mes), new[] { D(Aprob(c.Mes)), D(Compra(c.Mes)), D(Recepcion(c.Mes)) }),
                }, "days"),
            new("antiguedad", "Pedidos abiertos por antigüedad", "barras",
                new[] { "0 a 7 días", "8 a 30 días", "Más de 30 días" },
                new[] { new DashSerie("Pedidos", new decimal[] { b1.Count, b2.Count, b3.Count }) }, "int"),
        };

        var tablas = new List<DashTabla>
        {
            new("proveedores", "Top 10 proveedores del mes", new[] { "Código", "Proveedor", "Monto", "Documentos", "% del total" },
                new[] { "text", "text", "money", "int", "pct" }, topProv),
            new("oc-vencidas", "OC vencidas sin recibir (las 15 más antiguas)",
                new[] { "Almacén", "OC", "Proveedor", "Fecha de entrega", "Días de atraso", "Saldo por recibir" },
                new[] { "text", "text", "text", "date", "int", "money" }, filasVencidas),
            new("aprobadores", "Tiempo de aprobación por aprobador (mes)", new[] { "Aprobador", "Pedidos", "Días promedio" },
                new[] { "text", "int", "days" }, porAprobador),
            new("tipo-compra", "OC emitidas por tipo de compra (mes)", new[] { "Tipo de compra", "OC", "Monto neto" },
                new[] { "text", "int", "money" }, porTipo),
        };

        c.Notas.Add("El ciclo toma como inicio la fecha en que se creó el pedido.");
        return new DashboardResponse("abastecimiento", "Abastecimiento", c.Periodo, c.Moneda, c.Plantas, kpis, graficos, tablas, c.Notas);
    }
}
