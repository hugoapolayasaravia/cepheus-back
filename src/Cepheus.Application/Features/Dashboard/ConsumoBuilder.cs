using Cepheus.Domain.Logistica.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>Consumo y costos: quién consume, en qué y cuánto cuesta cada área, más servicios y herramientas pendientes.</summary>
public static class ConsumoBuilder
{
    public static async Task<DashboardResponse> ConstruirAsync(DashboardContext c, CancellationToken ct)
    {
        var mesAnt = c.Mes.AddMonths(-1);

        // ---------- Vales procesados (13 meses)
        var vales = await c.Uow.Logistica.Transacciones.Vales.Query().AsNoTracking()
            .Where(v => c.Plantas.Contains(v.PlantaCode) && v.Estado == EstadoVale.Procesado
                        && v.FechaEntrega >= c.Inicio13 && v.FechaEntrega < c.FinExcl)
            .Select(v => new
            {
                v.FechaEntrega, v.Neto, v.SubCentroCostoCode, SubCentro = v.SubCentroCosto.Name,
                Centro = v.SubCentroCosto.CentroCosto != null ? v.SubCentroCosto.CentroCosto.Name : "Sin centro de costo",
                v.TrabajadorCode, Paterno = v.Trabajador.PaternalSurname, Materno = v.Trabajador.MaternalSurname, Nombres = v.Trabajador.FirstNames
            }).ToListAsync(ct);
        decimal M(decimal neto, DateTime f) => c.Conv(neto, f);
        var consumoMes = DashboardContext.PorMes(vales, v => v.FechaEntrega, v => M(v.Neto, v.FechaEntrega));
        var valesMes = DashboardContext.PorMes(vales, v => v.FechaEntrega, _ => 1m);
        var promedioVale = new Dictionary<int, decimal>();
        foreach (var kv in valesMes) promedioVale[kv.Key] = consumoMes.GetValueOrDefault(kv.Key) / kv.Value;

        var delMes = vales.Where(v => v.FechaEntrega >= c.Mes && v.FechaEntrega < c.FinExcl).ToList();
        var delAnt = vales.Where(v => v.FechaEntrega >= mesAnt && v.FechaEntrega < c.Mes).ToList();
        var totalDelMes = delMes.Sum(v => M(v.Neto, v.FechaEntrega));

        var porCentro = delMes.GroupBy(v => v.Centro).Select(g => new { Centro = g.Key, Monto = g.Sum(v => M(v.Neto, v.FechaEntrega)) })
            .OrderByDescending(x => x.Monto).Take(10).ToList();

        var antPorSub = delAnt.GroupBy(v => v.SubCentroCostoCode).ToDictionary(g => g.Key, g => g.Sum(v => M(v.Neto, v.FechaEntrega)));
        var porSub = delMes.GroupBy(v => new { v.SubCentroCostoCode, v.SubCentro })
            .Select(g => new { g.Key.SubCentroCostoCode, g.Key.SubCentro, Monto = g.Sum(v => M(v.Neto, v.FechaEntrega)), Vales = g.Count() })
            .OrderByDescending(x => x.Monto).Take(15)
            .Select(x =>
            {
                var ant = antPorSub.GetValueOrDefault(x.SubCentroCostoCode);
                return new object?[]
                {
                    x.SubCentroCostoCode, x.SubCentro, x.Vales, DashboardContext.Redondear(x.Monto), DashboardContext.Redondear(ant),
                    ant > 0 ? DashboardContext.Redondear(100m * (x.Monto - ant) / ant) : 0m
                };
            }).ToList();

        var porTrabajador = delMes.GroupBy(v => new { v.TrabajadorCode, v.Paterno, v.Materno, v.Nombres })
            .Select(g => new { g.Key, Monto = g.Sum(v => M(v.Neto, v.FechaEntrega)), Vales = g.Count() })
            .OrderByDescending(x => x.Monto).Take(15)
            .Select(x => new object?[]
            {
                x.Key.TrabajadorCode, DashboardDatos.NombreTrabajador(x.Key.Paterno, x.Key.Materno, x.Key.Nombres), x.Vales,
                DashboardContext.Redondear(x.Monto)
            }).ToList();

        // ---------- Detalle del mes: artículos y familias
        var detalle = await c.Uow.Logistica.Transacciones.ValeDetalles.Query().AsNoTracking()
            .Where(d => c.Plantas.Contains(d.PlantaCode) && d.Vale.Estado == EstadoVale.Procesado
                        && d.Vale.FechaEntrega >= c.Mes && d.Vale.FechaEntrega < c.FinExcl && d.Estado != EstadoValeDetalle.Anulado)
            .Select(d => new
            {
                d.ArticuloCode, Articulo = d.Articulo.Name, Familia = d.Articulo.SubFamilia.Familia.Name,
                d.Cantidad, d.Total, d.Vale.FechaEntrega
            }).ToListAsync(ct);
        var porArticulo = detalle.GroupBy(d => new { d.ArticuloCode, d.Articulo })
            .Select(g => new { g.Key.ArticuloCode, g.Key.Articulo, Cant = g.Sum(d => d.Cantidad), Monto = g.Sum(d => M(d.Total, d.FechaEntrega)) })
            .OrderByDescending(x => x.Monto).ToList();
        var totalDet = porArticulo.Sum(x => x.Monto);
        decimal acum = 0m;
        var topArticulos = porArticulo.Take(20).Select(x =>
        {
            acum += x.Monto;
            return new object?[]
            {
                x.ArticuloCode, x.Articulo, DashboardContext.Redondear(x.Cant), DashboardContext.Redondear(x.Monto),
                totalDet > 0 ? DashboardContext.Redondear(100m * acum / totalDet) : 0m
            };
        }).ToList();
        var porFamilia = detalle.GroupBy(d => d.Familia).Select(g => new { Familia = g.Key, Monto = g.Sum(d => M(d.Total, d.FechaEntrega)) })
            .OrderByDescending(x => x.Monto).Take(10).ToList();

        // ---------- Anulaciones
        var anulados = (await c.Uow.Logistica.Transacciones.Vales.Query().AsNoTracking()
                .Where(v => c.Plantas.Contains(v.PlantaCode) && v.Estado == EstadoVale.Anulado
                            && v.FechaEntrega >= c.Inicio13 && v.FechaEntrega < c.FinExcl)
                .Select(v => v.FechaEntrega).ToListAsync(ct))
            .GroupBy(f => DashboardContext.Idx(f)).ToDictionary(g => g.Key, g => (decimal)g.Count());
        var pctAnulados = new Dictionary<int, decimal>();
        foreach (var k in c.Meses12.Prepend(c.Mes.AddMonths(-12)).Select(DashboardContext.Idx))
        {
            var total = valesMes.GetValueOrDefault(k) + anulados.GetValueOrDefault(k);
            if (total > 0) pctAnulados[k] = DashboardContext.Redondear(100m * anulados.GetValueOrDefault(k) / total);
        }

        // ---------- Servicios contratados (órdenes de servicio procesadas)
        var compras = await DashboardDatos.ComprasAsync(c, c.Inicio13, c.FinExcl, ct);
        var servicios = compras.Where(x => x.EsServicio).ToList();
        var serviciosMes = DashboardContext.PorMes(servicios, x => x.Fecha, x => c.Conv(x.Soles, x.Fecha));
        var serviciosProv = servicios.Where(x => x.Fecha >= c.Mes && x.Fecha < c.FinExcl)
            .GroupBy(x => new { x.ProveedorCode, x.ProveedorNombre })
            .Select(g => new { g.Key.ProveedorCode, g.Key.ProveedorNombre, Monto = g.Sum(x => c.Conv(x.Soles, x.Fecha)), Docs = g.Count() })
            .OrderByDescending(x => x.Monto).Take(10)
            .Select(x => new object?[] { x.ProveedorCode, x.ProveedorNombre, x.Docs, DashboardContext.Redondear(x.Monto) }).ToList();

        // ---------- Herramientas y máquinas retiradas sin devolver
        var pendientes = (await c.Uow.Logistica.Transacciones.ValeMaquinas.Query().AsNoTracking()
                .Where(m => c.Plantas.Contains(m.PlantaCode) && m.Estado == EstadoValeMaquina.Retirada && m.Vale.Estado != EstadoVale.Anulado)
                .Select(m => new
                {
                    m.PlantaCode, m.ValeCode, Maquina = m.Maquina.Name, m.Cantidad, m.FechaProceso,
                    Paterno = m.Vale.Trabajador.PaternalSurname, Materno = m.Vale.Trabajador.MaternalSurname, Nombres = m.Vale.Trabajador.FirstNames
                }).ToListAsync(ct))
            .OrderBy(m => m.FechaProceso).ToList();
        var filasPend = pendientes.Take(15).Select(m => new object?[]
        {
            DashboardDatos.NombreTrabajador(m.Paterno, m.Materno, m.Nombres), m.Maquina, DashboardContext.Redondear(m.Cantidad),
            m.FechaProceso, (int)(c.Hoy - m.FechaProceso.Date).TotalDays, m.PlantaCode + "-" + m.ValeCode
        }).ToList();

        var kpis = new List<DashKpi>
        {
            c.Kpi("consumo", "Consumo del mes", consumoMes, "money", nota: "Vales de salida procesados, neto de IGV."),
            c.Kpi("vales", "Vales procesados", valesMes, "int"),
            c.Kpi("promedio", "Consumo promedio por vale", promedioVale, "money"),
            c.Kpi("anulados", "% de vales anulados", pctAnulados, "pct", menorEsMejor: true, nota: "Anulados ÷ (procesados + anulados) del mes."),
            c.Kpi("servicios", "Servicios contratados del mes", serviciosMes, "money", nota: "Órdenes de servicio procesadas, neto de IGV."),
            new("herramientas", "Herramientas sin devolver", pendientes.Count, null, null, "int", true,
                $"{pendientes.Count(m => (c.Hoy - m.FechaProceso.Date).TotalDays > 30)} con más de 30 días. Foto de hoy."),
        };

        var etq = c.Meses12.Select(DashboardContext.Etiqueta).ToList();
        var graficos = new List<DashGrafico>
        {
            new("consumo-servicios", "Consumo y servicios por mes", "barras", etq,
                new[] { new DashSerie("Consumo", c.Serie12(consumoMes)), new DashSerie("Servicios", c.Serie12(serviciosMes)) }, "money"),
            new("anulados", "% de vales anulados", "linea", etq, new[] { new DashSerie("Anulados", c.Serie12(pctAnulados)) }, "pct"),
            new("centro", "Consumo por centro de costo (mes)", "barras", porCentro.Select(x => x.Centro).ToList(),
                new[] { new DashSerie("Consumo", porCentro.Select(x => DashboardContext.Redondear(x.Monto)).ToList()) }, "money"),
            new("familia", "Consumo por familia (mes)", "barras", porFamilia.Select(x => x.Familia).ToList(),
                new[] { new DashSerie("Consumo", porFamilia.Select(x => DashboardContext.Redondear(x.Monto)).ToList()) }, "money"),
        };

        var tablas = new List<DashTabla>
        {
            new("sub-centros", "Consumo por sub centro de costo (top 15 del mes)",
                new[] { "Código", "Sub centro de costo", "Vales", "Mes", "Mes anterior", "Variación" },
                new[] { "text", "text", "int", "money", "money", "pct" }, porSub),
            new("articulos", "Artículos más consumidos (top 20 del mes)", new[] { "Código", "Artículo", "Cantidad", "Valor", "% acumulado" },
                new[] { "text", "text", "int", "money", "pct" }, topArticulos),
            new("trabajadores", "Consumo por trabajador (top 15 del mes)", new[] { "Código", "Trabajador", "Vales", "Valor" },
                new[] { "text", "text", "int", "money" }, porTrabajador),
            new("servicios", "Servicios por proveedor (top 10 del mes)", new[] { "Código", "Proveedor", "Órdenes", "Monto" },
                new[] { "text", "text", "int", "money" }, serviciosProv),
            new("herramientas", "Herramientas y máquinas sin devolver (las 15 más antiguas)",
                new[] { "Trabajador", "Herramienta", "Cantidad", "Retirada", "Días fuera", "Vale" },
                new[] { "text", "text", "int", "date", "int", "text" }, filasPend),
        };

        c.Notas.Add("Consumo por fecha de entrega del vale. Las columnas «mes anterior» y «variación» comparan contra el mes previo al elegido.");
        return new DashboardResponse("consumo", "Consumo y costos", c.Periodo, c.Moneda, c.Plantas, kpis, graficos, tablas, c.Notas);
    }
}
