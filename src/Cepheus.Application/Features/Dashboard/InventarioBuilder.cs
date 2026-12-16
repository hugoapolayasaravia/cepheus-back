using Cepheus.Domain.Logistica.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>Inventario: capital inmovilizado, rotación, faltantes y excesos, mermas y sugerencias de compra.</summary>
public static class InventarioBuilder
{
    private sealed record Stock(string Planta, string PlantaNombre, string Articulo, string Nombre, string Abc,
        decimal Cantidad, decimal Costo, decimal Min, decimal Max);

    public static async Task<DashboardResponse> ConstruirAsync(DashboardContext c, CancellationToken ct)
    {
        var inv = await DashboardDatos.InventarioPorMesAsync(c, ct);
        var kMes = DashboardContext.Idx(c.Mes);

        // ---------- Stock actual con existencias
        var stocks = (await c.Uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
                .Where(s => c.Plantas.Contains(s.PlantaCode) && s.Quantity > 0)
                .Select(s => new
                {
                    s.PlantaCode, PlantaNombre = s.Planta.Name, s.ArticuloCode, Nombre = s.Articulo.Name, Abc = s.Articulo.AbcClass,
                    s.Quantity, Costo = s.AverageCost ?? s.UnitCost, s.MinStock, s.MaxStock
                }).ToListAsync(ct))
            .Select(s => new Stock(s.PlantaCode, s.PlantaNombre, s.ArticuloCode, s.Nombre, s.Abc.ToString(),
                s.Quantity, s.Costo, s.MinStock, s.MaxStock)).ToList();
        decimal V(Stock s) => c.Conv(s.Cantidad * s.Costo, c.Hoy);

        var porAlmacen = stocks.GroupBy(s => new { s.Planta, s.PlantaNombre })
            .Select(g => new { g.Key.Planta, g.Key.PlantaNombre, Valor = g.Sum(V), Arts = g.Count() })
            .OrderByDescending(x => x.Valor).ToList();
        var totalValor = porAlmacen.Sum(x => x.Valor);
        var porAbc = stocks.GroupBy(s => s.Abc).OrderBy(g => g.Key)
            .Select(g => new { Abc = g.Key, Valor = g.Sum(V), Arts = g.Count() }).ToList();

        // ---------- Bajo mínimo (incluye los que están en cero)
        var bajoMin = (await c.Uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
                .Where(s => c.Plantas.Contains(s.PlantaCode) && s.MinStock > 0 && s.Quantity < s.MinStock)
                .Select(s => new { s.PlantaCode, s.ArticuloCode, Nombre = s.Articulo.Name, s.Quantity, s.MinStock })
                .ToListAsync(ct))
            .OrderByDescending(s => (s.MinStock - s.Quantity) / s.MinStock).ToList();

        // ---------- Sobre máximo
        var sobreMax = stocks.Where(s => s.Max > 0 && s.Cantidad > s.Max)
            .Select(s => new { s, Exceso = c.Conv((s.Cantidad - s.Max) * s.Costo, c.Hoy) })
            .OrderByDescending(x => x.Exceso).ToList();
        var excesoTotal = sobreMax.Sum(x => x.Exceso);

        // ---------- Sin movimiento: última salida de cada artículo en cada almacén (últimos 365 días)
        var desdeMov = c.Hoy.AddDays(-365);
        var ultimas = (await c.Uow.Logistica.Transacciones.MovimientosArticulo.Query().AsNoTracking()
                .Where(m => c.Plantas.Contains(m.PlantaCode) && m.Tipo == TipoMovimientoArticulo.Salida && m.FechaMovimiento >= desdeMov)
                .GroupBy(m => new { m.PlantaCode, m.ArticuloCode })
                .Select(g => new { g.Key.PlantaCode, g.Key.ArticuloCode, Ultima = g.Max(x => x.FechaMovimiento) })
                .ToListAsync(ct))
            .ToDictionary(x => (x.PlantaCode, x.ArticuloCode), x => x.Ultima);
        int DiasSin(Stock s) => ultimas.TryGetValue((s.Planta, s.Articulo), out var u) ? (int)(c.Hoy - u.Date).TotalDays : 366;
        var sin180 = stocks.Where(s => DiasSin(s) > 180).ToList();
        var sin365 = stocks.Where(s => DiasSin(s) > 365).ToList();
        var topSin = sin180.OrderByDescending(V).Take(15)
            .Select(s => new object?[] { s.PlantaNombre, s.Articulo, s.Nombre, DashboardContext.Redondear(s.Cantidad),
                DiasSin(s) > 365 ? "Más de 365" : DiasSin(s).ToString(), DashboardContext.Redondear(V(s)) }).ToList();

        // ---------- Rotación: consumo de 12 meses ÷ inventario promedio
        var ini12 = c.Mes.AddMonths(-11);
        var consumo12 = (await c.Uow.Logistica.Transacciones.Vales.Query().AsNoTracking()
                .Where(v => c.Plantas.Contains(v.PlantaCode) && v.Estado == EstadoVale.Procesado
                            && v.FechaEntrega >= ini12 && v.FechaEntrega < c.FinExcl)
                .Select(v => new { v.FechaEntrega, v.Neto }).ToListAsync(ct))
            .Sum(v => c.Conv(v.Neto, v.FechaEntrega));
        var meses12 = c.Meses12.Select(m => inv.GetValueOrDefault(DashboardContext.Idx(m))).Where(x => x > 0).ToList();
        var promInv = meses12.Count == 0 ? 0m : meses12.Average();
        var rotacion = promInv > 0 ? consumo12 / promInv : 0m;
        var diasInv = rotacion > 0 ? DashboardContext.Redondear(365m / rotacion) : 0m;

        // ---------- Ajustes de inventario (detalle procesado): sobrantes y faltantes por mes
        var ajustes = await c.Uow.Logistica.Transacciones.AjusteInventarioDetalles.Query().AsNoTracking()
            .Where(d => c.Plantas.Contains(d.PlantaCode) && d.Estado == EstadoAjusteInventarioDetalle.Procesado
                        && d.Ajuste.FechaEntrega >= c.Inicio13 && d.Ajuste.FechaEntrega < c.FinExcl)
            .Select(d => new { d.Ajuste.FechaEntrega, d.Tipo, d.Total }).ToListAsync(ct);
        var faltantesMes = DashboardContext.PorMes(ajustes.Where(a => a.Tipo == TipoAjusteInventario.Faltante), a => a.FechaEntrega, a => c.Conv(Math.Abs(a.Total), a.FechaEntrega));
        var sobrantesMes = DashboardContext.PorMes(ajustes.Where(a => a.Tipo == TipoAjusteInventario.Sobrante), a => a.FechaEntrega, a => c.Conv(Math.Abs(a.Total), a.FechaEntrega));

        // ---------- Sugerencias de compra pendientes
        var sugerencias = await c.Uow.Logistica.Transacciones.PlaniSugerencias.Query().AsNoTracking()
            .Where(s => s.Estado == EstadoPlaniSugerencia.Pendiente && c.Plantas.Contains(s.Corrida.PlantaCode))
            .Select(s => s.ValorSugerido).ToListAsync(ct);

        var kpis = new List<DashKpi>
        {
            new("inventario", "Valor del inventario", c.En(inv, 0),
                inv.ContainsKey(DashboardContext.Idx(c.Mes.AddMonths(-1))) ? c.En(inv, 1) : null,
                inv.ContainsKey(DashboardContext.Idx(c.Mes.AddMonths(-12))) ? c.En(inv, 12) : null, "money", false,
                "Cantidad × costo promedio al cierre del mes."),
            new("dias-inv", "Días de inventario", diasInv, null, null, "days", true,
                $"365 ÷ rotación. Rotación 12 meses: {rotacion:0.0} veces (consumo ÷ inventario promedio)."),
            new("articulos", "Artículos con existencias", stocks.Count, null, null, "int", false, "Combinaciones artículo-almacén con stock. Foto de hoy."),
            new("bajo-minimo", "Artículos bajo el mínimo", bajoMin.Count, null, null, "int", true, "Incluye los que están en cero. Foto de hoy."),
            new("exceso", "Valor sobre el stock máximo", DashboardContext.Redondear(excesoTotal), null, null, "money", true,
                $"{sobreMax.Count} artículos por encima del máximo. Foto de hoy."),
            new("sin-mov", "Capital sin salidas en 180 días", DashboardContext.Redondear(sin180.Sum(V)), null, null, "money", true,
                $"{sin180.Count} artículos; {sin365.Count} sin salidas en más de 365 días ({DashboardContext.Redondear(sin365.Sum(V)):N2})."),
            c.Kpi("mermas", "Faltantes por ajuste del mes", faltantesMes, "money", menorEsMejor: true, nota: "Ajustes de inventario procesados con tipo Faltante."),
            new("sugerencias", "Sugerencias de compra pendientes", DashboardContext.Redondear(c.Conv(sugerencias.Sum(), c.Hoy)), null, null, "money", false,
                $"{sugerencias.Count} líneas de la planificación aún sin convertir en pedido."),
        };

        var etq = c.Meses12.Select(DashboardContext.Etiqueta).ToList();
        var graficos = new List<DashGrafico>
        {
            new("inventario", "Valor del inventario al cierre", "linea", etq, new[] { new DashSerie("Inventario", c.Serie12(inv)) }, "money"),
            new("almacen", "Valor por almacén (top 10, hoy)", "barras", porAlmacen.Take(10).Select(x => x.PlantaNombre).ToList(),
                new[] { new DashSerie("Valor", porAlmacen.Take(10).Select(x => DashboardContext.Redondear(x.Valor)).ToList()) }, "money"),
            new("abc", "Valor por clase ABC (hoy)", "barras", porAbc.Select(x => "Clase " + x.Abc).ToList(),
                new[] { new DashSerie("Valor", porAbc.Select(x => DashboardContext.Redondear(x.Valor)).ToList()) }, "money"),
            new("ajustes", "Ajustes de inventario por mes", "apiladas", etq,
                new[] { new DashSerie("Faltantes", c.Serie12(faltantesMes)), new DashSerie("Sobrantes", c.Serie12(sobrantesMes)) }, "money"),
        };

        var tablas = new List<DashTabla>
        {
            new("almacenes", "Inventario por almacén (hoy)", new[] { "Código", "Almacén", "Artículos", "Valor", "% del total" },
                new[] { "text", "text", "int", "money", "pct" },
                porAlmacen.Select(x => new object?[] { x.Planta, x.PlantaNombre, x.Arts, DashboardContext.Redondear(x.Valor),
                    totalValor > 0 ? DashboardContext.Redondear(100m * x.Valor / totalValor) : 0m }).ToList()),
            new("sin-movimiento", "Mayor capital sin salidas en 180 días (top 15)",
                new[] { "Almacén", "Código", "Artículo", "Cantidad", "Días sin salida", "Valor" },
                new[] { "text", "text", "text", "int", "text", "money" }, topSin),
            new("bajo-minimo", "Artículos más por debajo del mínimo (top 15)",
                new[] { "Almacén", "Código", "Artículo", "Stock", "Mínimo", "Faltan" },
                new[] { "text", "text", "text", "int", "int", "int" },
                bajoMin.Take(15).Select(s => new object?[] { s.PlantaCode, s.ArticuloCode, s.Nombre, DashboardContext.Redondear(s.Quantity),
                    DashboardContext.Redondear(s.MinStock), DashboardContext.Redondear(s.MinStock - s.Quantity) }).ToList()),
            new("sobre-maximo", "Mayor valor sobre el máximo (top 15)",
                new[] { "Almacén", "Código", "Artículo", "Stock", "Máximo", "Valor del exceso" },
                new[] { "text", "text", "text", "int", "int", "money" },
                sobreMax.Take(15).Select(x => new object?[] { x.s.PlantaNombre, x.s.Articulo, x.s.Nombre, DashboardContext.Redondear(x.s.Cantidad),
                    DashboardContext.Redondear(x.s.Max), DashboardContext.Redondear(x.Exceso) }).ToList()),
        };

        if (!inv.ContainsKey(kMes))
            c.Notas.Add("El mes elegido no tiene cierre mensual registrado: su valor no aparece en la serie.");
        c.Notas.Add("Valorización con el costo promedio del artículo. Las cifras «hoy» no cambian con el periodo elegido.");
        c.Notas.Add("«Sin salidas» mira los movimientos de salida del kardex de los últimos 365 días.");
        return new DashboardResponse("inventario", "Inventario", c.Periodo, c.Moneda, c.Plantas, kpis, graficos, tablas, c.Notas);
    }
}
