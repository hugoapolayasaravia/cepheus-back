using Cepheus.Domain.Logistica.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>Portada ejecutiva: 8 cifras con variación, 4 gráficos de 12 meses y una tabla de alertas.</summary>
public static class PortadaBuilder
{
    public static async Task<DashboardResponse> ConstruirAsync(DashboardContext c, CancellationToken ct)
    {
        // ---------- Compras y consumo
        var compras = await DashboardDatos.ComprasAsync(c, c.Inicio13, c.FinExcl, ct);
        var comprasMes = DashboardContext.PorMes(compras, x => x.Fecha, x => c.Conv(x.Soles, x.Fecha));

        var vales = await c.Uow.Logistica.Transacciones.Vales.Query().AsNoTracking()
            .Where(v => c.Plantas.Contains(v.PlantaCode) && v.Estado == EstadoVale.Procesado
                        && v.FechaEntrega >= c.Inicio13 && v.FechaEntrega < c.FinExcl)
            .Select(v => new { v.FechaEntrega, v.Neto }).ToListAsync(ct);
        var consumoMes = DashboardContext.PorMes(vales, v => v.FechaEntrega, v => c.Conv(v.Neto, v.FechaEntrega));

        // ---------- Inventario: saldo de cierre de cada mes (cantidad × costo promedio)
        var desdeP = c.Inicio13.ToString("yyyyMM");
        var hastaP = c.Mes.ToString("yyyyMM");
        var saldos = await c.Uow.Logistica.Transacciones.SaldosMensualesArticulo.Query().AsNoTracking()
            .Where(s => c.Plantas.Contains(s.PlantaCode)
                        && string.Compare(s.PeriodCode, desdeP) >= 0 && string.Compare(s.PeriodCode, hastaP) <= 0)
            .GroupBy(s => s.PeriodCode)
            .Select(g => new { Periodo = g.Key, Valor = g.Sum(x => x.Quantity * x.AverageCost) })
            .ToListAsync(ct);
        var inventarioMes = new Dictionary<int, decimal>();
        foreach (var s in saldos)
        {
            if (s.Periodo.Length != 6 || !int.TryParse(s.Periodo[..4], out var y) || !int.TryParse(s.Periodo[4..], out var m)) continue;
            var finMes = new DateTime(y, m, 1).AddMonths(1).AddDays(-1);
            inventarioMes[y * 12 + m] = c.Conv(s.Valor, finMes);
        }
        // Mes en curso todavía sin cierre: se valoriza con el stock actual.
        var kMes = DashboardContext.Idx(c.Mes);
        if (!inventarioMes.ContainsKey(kMes) && c.Mes == new DateTime(c.Hoy.Year, c.Hoy.Month, 1))
        {
            var actual = await c.Uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
                .Where(s => c.Plantas.Contains(s.PlantaCode))
                .SumAsync(s => (decimal?)(s.Quantity * (s.AverageCost ?? s.UnitCost)), ct) ?? 0m;
            inventarioMes[kMes] = c.Conv(actual, c.Hoy);
        }

        // ---------- Pedidos abiertos (foto de hoy)
        var pedidos = await DashboardDatos.PedidosAbiertosAsync(c, ct);
        var pedidosCount = pedidos.Count;
        var pedidos30 = pedidos.Count(p => (c.Hoy - p.Creado.Date).TotalDays > 30);

        // ---------- Mantenimiento
        var ots = await DashboardDatos.OtVentanaAsync(c, ct);
        var otAbiertasMes = new Dictionary<int, decimal>();
        foreach (var m in c.Meses12.Prepend(c.Mes.AddMonths(-12)))
            otAbiertasMes[DashboardContext.Idx(m)] = DashboardDatos.OtAbiertasAl(ots, m.AddMonths(1));
        var otViejas = ots.Count(o => DashboardDatos.OtAbiertas.Contains(o.Estado) && (c.Hoy - o.FechaProceso.Date).TotalDays > 30);

        var (dispMes, horasParadaMes) = await DashboardDatos.DisponibilidadAsync(c, ct);

        var costos = await DashboardDatos.CostosOtAsync(c, c.Inicio13, c.FinExcl, ct);
        var costoMes = DashboardContext.PorMes(costos, x => x.Fecha, x => c.Conv(x.Materiales + x.ManoObra, x.Fecha));

        // ---------- Artículos bajo el mínimo (foto de hoy)
        var bajoMinimo = await c.Uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
            .CountAsync(s => c.Plantas.Contains(s.PlantaCode) && s.MinStock > 0 && s.Quantity < s.MinStock, ct);

        // ---------- OC vencidas sin recibir (alerta)
        var ocVencidas = await c.Uow.Logistica.Transacciones.OrdenesCompra.Query().AsNoTracking()
            .CountAsync(o => c.Plantas.Contains(o.PlantaCode)
                             && (o.Estado == EstadoOrdenCompra.Aprobado || o.Estado == EstadoOrdenCompra.EntregaParcial)
                             && o.FechaEntrega < c.Hoy, ct);

        var kpis = new List<DashKpi>
        {
            c.Kpi("compras", "Compras recibidas del mes", comprasMes, "money", nota: "Neto de IGV: notas de ingreso y órdenes de servicio procesadas."),
            c.Kpi("consumo", "Consumo del mes", consumoMes, "money", nota: "Vales de salida procesados, neto de IGV."),
            new("inventario", "Valor del inventario", c.En(inventarioMes, 0), inventarioMes.ContainsKey(DashboardContext.Idx(c.Mes.AddMonths(-1))) ? c.En(inventarioMes, 1) : null,
                inventarioMes.ContainsKey(DashboardContext.Idx(c.Mes.AddMonths(-12))) ? c.En(inventarioMes, 12) : null, "money", false,
                "Cantidad × costo promedio al cierre del mes."),
            new("pedidos", "Pedidos pendientes de atender", pedidosCount, null, null, "int", true,
                $"{pedidos30} con más de 30 días. Foto de hoy."),
            c.Kpi("disponibilidad", "Disponibilidad de equipos", dispMes, "pct", nota: "1 − horas de parada ÷ horas de las unidades que reportaron horómetro."),
            c.Kpi("ot", "Órdenes de trabajo abiertas", otAbiertasMes, "int", menorEsMejor: true, nota: "Abiertas al cierre del mes."),
            c.Kpi("costo-mant", "Costo de mantenimiento del mes", costoMes, "money", menorEsMejor: true, nota: "Materiales + mano de obra cargados a las OT."),
            new("bajo-minimo", "Artículos bajo el mínimo", bajoMinimo, null, null, "int", true, "Stock menor al mínimo del almacén. Foto de hoy."),
        };

        var etq = c.Meses12.Select(DashboardContext.Etiqueta).ToList();
        var graficos = new List<DashGrafico>
        {
            new("compras-consumo", "Compras recibidas vs consumo", "barras", etq,
                new[] { new DashSerie("Compras", c.Serie12(comprasMes)), new DashSerie("Consumo", c.Serie12(consumoMes)) }, "money"),
            new("inventario", "Valor del inventario al cierre", "linea", etq,
                new[] { new DashSerie("Inventario", c.Serie12(inventarioMes)) }, "money"),
            new("costo-mant", "Costo de mantenimiento", "barras", etq,
                new[] { new DashSerie("Costo", c.Serie12(costoMes)) }, "money"),
            new("disponibilidad", "Disponibilidad de equipos (%)", "linea", etq,
                new[] { new DashSerie("Disponibilidad", c.Serie12(dispMes)) }, "pct"),
        };

        var alertas = new List<object?[]>
        {
            new object?[] { "Pedidos con más de 30 días sin cerrarse", pedidos30, "Abastecimiento" },
            new object?[] { "Órdenes de compra vencidas sin recibir", ocVencidas, "Abastecimiento" },
            new object?[] { "Artículos bajo el stock mínimo", bajoMinimo, "Inventario" },
            new object?[] { "OT abiertas con más de 30 días", otViejas, "Mantenimiento" },
        };
        var tablas = new List<DashTabla>
        {
            new("alertas", "Alertas", new[] { "Alerta", "Cantidad", "Tablero" }, new[] { "text", "int", "text" }, alertas)
        };

        if (!inventarioMes.ContainsKey(kMes))
            c.Notas.Add("El valor del inventario del mes elegido no tiene cierre mensual registrado todavía.");
        if (!dispMes.ContainsKey(kMes))
            c.Notas.Add("No hay lecturas de horómetro en el mes elegido: la disponibilidad no se puede calcular.");

        return new DashboardResponse("portada", "Portada ejecutiva", c.Periodo, c.Moneda, c.Plantas, kpis, graficos, tablas, c.Notas);
    }
}
