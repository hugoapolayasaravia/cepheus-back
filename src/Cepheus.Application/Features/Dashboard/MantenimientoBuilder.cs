using Cepheus.Domain.Mantenimiento.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>Mantenimiento: disponibilidad, paradas, costo, cumplimiento y backlog de órdenes de trabajo.</summary>
public static class MantenimientoBuilder
{
    private sealed record OtInfo(string Planta, string Code, string EquipoCode, string EquipoName, string TipoOrden, string Especialidad);

    public static async Task<DashboardResponse> ConstruirAsync(DashboardContext c, CancellationToken ct)
    {
        var ini13 = c.Inicio13;
        var fin = c.FinExcl;
        var ini = c.Mes;

        // ---------- Disponibilidad y horas de parada
        var (dispMes, horasMes) = await DashboardDatos.DisponibilidadAsync(c, ct);

        // ---------- OT creadas, concluidas y abiertas
        var creadas = await c.Uow.Mantenimiento.Transacciones.OrdenesTrabajo.Query().AsNoTracking()
            .Where(o => c.Plantas.Contains(o.PlantaCode) && o.FechaProceso >= ini13 && o.FechaProceso < fin)
            .Select(o => new { o.FechaProceso, Preventiva = o.PlanMantenimientoPreventivoCode != null }).ToListAsync(ct);
        var concluidas = await c.Uow.Mantenimiento.Transacciones.OrdenesTrabajo.Query().AsNoTracking()
            .Where(o => c.Plantas.Contains(o.PlantaCode) && o.Estado == EstadoOrdenTrabajo.Concluida
                        && o.FechaTermino != null && o.FechaTermino >= ini13 && o.FechaTermino < fin)
            .Select(o => new { o.FechaProceso, FechaTermino = o.FechaTermino!.Value, Especialidad = o.Especialidad.Name }).ToListAsync(ct);
        var ventana = await DashboardDatos.OtVentanaAsync(c, ct);

        var creadasMes = DashboardContext.PorMes(creadas, o => o.FechaProceso, _ => 1m);
        var concluidasMes = DashboardContext.PorMes(concluidas, o => o.FechaTermino, _ => 1m);
        var abiertasMes = new Dictionary<int, decimal>();
        foreach (var m in c.Meses12.Prepend(c.Mes.AddMonths(-12)))
            abiertasMes[DashboardContext.Idx(m)] = DashboardDatos.OtAbiertasAl(ventana, m.AddMonths(1));

        var preventivasMes = DashboardContext.PorMes(creadas.Where(o => o.Preventiva), o => o.FechaProceso, _ => 1m);
        var pctPrev = new Dictionary<int, decimal>();
        foreach (var kv in creadasMes)
            pctPrev[kv.Key] = DashboardContext.Redondear(100m * preventivasMes.GetValueOrDefault(kv.Key) / kv.Value);

        var diasEjec = concluidas.GroupBy(o => DashboardContext.Idx(o.FechaTermino))
            .ToDictionary(g => g.Key, g => DashboardContext.Redondear((decimal)g.Average(o => Math.Max(0, (o.FechaTermino - o.FechaProceso).TotalDays))));

        // ---------- Costos (13 meses)
        var costos = await DashboardDatos.CostosOtAsync(c, ini13, fin, ct);
        var costoMes = DashboardContext.PorMes(costos, x => x.Fecha, x => c.Conv(x.Materiales + x.ManoObra, x.Fecha));
        var matMes = DashboardContext.PorMes(costos, x => x.Fecha, x => c.Conv(x.Materiales, x.Fecha));
        var moMes = DashboardContext.PorMes(costos, x => x.Fecha, x => c.Conv(x.ManoObra, x.Fecha));

        // ---------- Detalle del mes elegido
        var costosDelMes = costos.Where(x => x.Fecha >= ini && x.Fecha < fin).ToList();
        var horasHombre = await c.Uow.Mantenimiento.Transacciones.OTResponsables.Query().AsNoTracking()
            .Where(r => c.Plantas.Contains(r.PlantaCode) && r.FechaProceso >= ini && r.FechaProceso < fin)
            .Select(r => new { r.PlantaCode, r.OrdenTrabajoCode, r.TiempoProceso }).ToListAsync(ct);

        var codigos = costosDelMes.Select(x => x.OtCode).Union(horasHombre.Select(h => h.OrdenTrabajoCode)).Distinct().ToList();
        var info = codigos.Count == 0
            ? new Dictionary<(string, string), OtInfo>()
            : (await c.Uow.Mantenimiento.Transacciones.OrdenesTrabajo.Query().AsNoTracking()
                .Where(o => c.Plantas.Contains(o.PlantaCode) && codigos.Contains(o.Code))
                .Select(o => new OtInfo(o.PlantaCode, o.Code, o.EquipoCode, o.Equipo.Name, o.TipoOrden.Name, o.Especialidad.Name))
                .ToListAsync(ct)).ToDictionary(o => (o.Planta, o.Code));

        OtInfo? Info(string planta, string code) => info.TryGetValue((planta, code), out var i) ? i : null;

        var costoPorEquipo = costosDelMes
            .Select(x => new { I = Info(x.PlantaCode, x.OtCode), x })
            .Where(x => x.I != null)
            .GroupBy(x => new { x.I!.EquipoCode, x.I.EquipoName })
            .Select(g => new
            {
                g.Key.EquipoCode, g.Key.EquipoName,
                Ots = g.Select(x => x.x.OtCode).Distinct().Count(),
                Mat = g.Sum(x => c.Conv(x.x.Materiales, x.x.Fecha)),
                Mo = g.Sum(x => c.Conv(x.x.ManoObra, x.x.Fecha))
            })
            .OrderByDescending(x => x.Mat + x.Mo).Take(10)
            .Select(x => new object?[]
            {
                x.EquipoCode, x.EquipoName, x.Ots, DashboardContext.Redondear(x.Mat), DashboardContext.Redondear(x.Mo),
                DashboardContext.Redondear(x.Mat + x.Mo)
            }).ToList();

        var porTipo = costosDelMes
            .Select(x => new { I = Info(x.PlantaCode, x.OtCode), x })
            .Where(x => x.I != null)
            .GroupBy(x => x.I!.TipoOrden)
            .Select(g => new object?[]
            {
                g.Key, g.Select(x => x.x.OtCode).Distinct().Count(),
                DashboardContext.Redondear(g.Sum(x => c.Conv(x.x.Materiales + x.x.ManoObra, x.x.Fecha)))
            }).OrderByDescending(f => (decimal)f[2]!).ToList();

        var hhPorEsp = horasHombre
            .Select(h => new { I = Info(h.PlantaCode, h.OrdenTrabajoCode), h.TiempoProceso })
            .Where(h => h.I != null)
            .GroupBy(h => h.I!.Especialidad)
            .ToDictionary(g => g.Key, g => g.Sum(h => h.TiempoProceso));
        var concluidasDelMes = concluidas.Where(o => o.FechaTermino >= ini && o.FechaTermino < fin).ToList();
        var ejecPorEsp = concluidasDelMes.GroupBy(o => o.Especialidad)
            .ToDictionary(g => g.Key, g => new { N = g.Count(), Dias = (decimal)g.Average(o => Math.Max(0, (o.FechaTermino - o.FechaProceso).TotalDays)) });
        var porEspecialidad = ejecPorEsp.Keys.Union(hhPorEsp.Keys).OrderBy(k => k)
            .Select(k => new object?[]
            {
                k, ejecPorEsp.TryGetValue(k, out var e) ? e.N : 0,
                ejecPorEsp.TryGetValue(k, out var e2) ? DashboardContext.Redondear(e2.Dias) : 0m,
                DashboardContext.Redondear(hhPorEsp.GetValueOrDefault(k))
            }).ToList();

        // ---------- Paradas del mes: Pareto de fallas y equipos con paradas repetidas
        var paradas = await c.Uow.Mantenimiento.Transacciones.UnidadesParada.Query().AsNoTracking()
            .Where(p => c.Plantas.Contains(p.PlantaAfectadaCode) && p.Fecha >= ini && p.Fecha < fin && p.Estado != EstadoEquipo.Operativo)
            .Select(p => new { p.SubCentroCostoCode, SubCentro = p.SubCentroCosto.Name, p.Horas, Falla = p.Falla != null ? p.Falla.Name : "Sin falla indicada" })
            .ToListAsync(ct);
        var pareto = paradas.GroupBy(p => p.Falla).Select(g => new { Falla = g.Key, Horas = g.Sum(p => p.Horas) })
            .OrderByDescending(x => x.Horas).Take(10).ToList();
        var repetidas = paradas.GroupBy(p => new { p.SubCentroCostoCode, p.SubCentro })
            .Where(g => g.Count() >= 3)
            .Select(g => new object?[] { g.Key.SubCentroCostoCode, g.Key.SubCentro, g.Count(), DashboardContext.Redondear(g.Sum(p => p.Horas)) })
            .OrderByDescending(f => (int)f[2]!).Take(15).ToList();

        // ---------- Backlog actual
        var backlog = await c.Uow.Mantenimiento.Transacciones.OrdenesTrabajo.Query().AsNoTracking()
            .Where(o => c.Plantas.Contains(o.PlantaCode) && DashboardDatos.OtAbiertas.Contains(o.Estado))
            .Select(o => new { o.Estado, o.FechaProceso, Prioridad = o.Prioridad.Name }).ToListAsync(ct);
        int Dias(DateTime d) => (int)(c.Hoy - d.Date).TotalDays;
        var porPrioridad = backlog.GroupBy(o => o.Prioridad).OrderBy(g => g.Key)
            .Select(g => new object?[]
            {
                g.Key, g.Count(o => Dias(o.FechaProceso) <= 7), g.Count(o => Dias(o.FechaProceso) is > 7 and <= 30),
                g.Count(o => Dias(o.FechaProceso) > 30), g.Count()
            }).ToList();
        decimal Cuenta(EstadoOrdenTrabajo e) => backlog.Count(o => o.Estado == e);

        var kpis = new List<DashKpi>
        {
            c.Kpi("disponibilidad", "Disponibilidad de equipos", dispMes, "pct", nota: "1 − horas de parada ÷ horas de las unidades que reportaron horómetro."),
            c.Kpi("horas-parada", "Horas de parada", horasMes, "hours", menorEsMejor: true, nota: "Paradas no programadas con equipo inoperativo o en mantenimiento."),
            c.Kpi("ot-abiertas", "OT abiertas al cierre", abiertasMes, "int", menorEsMejor: true),
            c.Kpi("ot-concluidas", "OT concluidas en el mes", concluidasMes, "int"),
            c.Kpi("preventivo", "% de OT preventivas", pctPrev, "pct", nota: "OT creadas en el mes que vienen de un plan preventivo."),
            c.Kpi("tiempo-ejec", "Días de ejecución de una OT", diasEjec, "days", menorEsMejor: true, nota: "Fecha de término − fecha de proceso, de las OT concluidas."),
            c.Kpi("costo", "Costo de mantenimiento del mes", costoMes, "money", menorEsMejor: true, nota: "Materiales + mano de obra cargados a las OT."),
        };

        var etq = c.Meses12.Select(DashboardContext.Etiqueta).ToList();
        var graficos = new List<DashGrafico>
        {
            new("disponibilidad", "Disponibilidad de equipos (%)", "linea", etq,
                new[] { new DashSerie("Disponibilidad", c.Serie12(dispMes)) }, "pct"),
            new("horas-parada", "Horas de parada por mes", "barras", etq,
                new[] { new DashSerie("Horas", c.Serie12(horasMes)) }, "hours"),
            new("costo", "Costo de mantenimiento por mes", "apiladas", etq,
                new[] { new DashSerie("Materiales", c.Serie12(matMes)), new DashSerie("Mano de obra", c.Serie12(moMes)) }, "money"),
            new("ot-flujo", "OT creadas y concluidas", "barras", etq,
                new[] { new DashSerie("Creadas", c.Serie12(creadasMes)), new DashSerie("Concluidas", c.Serie12(concluidasMes)) }, "int"),
            new("pareto", "Horas de parada por falla (mes)", "barras", pareto.Select(p => p.Falla).ToList(),
                new[] { new DashSerie("Horas", pareto.Select(p => DashboardContext.Redondear(p.Horas)).ToList()) }, "hours"),
            new("backlog", "OT abiertas por estado (hoy)", "barras",
                new[] { "Pendiente", "Espera aprobación", "Aprobada", "En proceso" },
                new[] { new DashSerie("OT", new[] { Cuenta(EstadoOrdenTrabajo.Pendiente), Cuenta(EstadoOrdenTrabajo.EsperaAprobacion),
                    Cuenta(EstadoOrdenTrabajo.Aprobada), Cuenta(EstadoOrdenTrabajo.EnProceso) }) }, "int"),
        };

        var tablas = new List<DashTabla>
        {
            new("costo-equipo", "Costo por equipo, top 10 del mes", new[] { "Código", "Equipo", "OT", "Materiales", "Mano de obra", "Total" },
                new[] { "text", "text", "int", "money", "money", "money" }, costoPorEquipo),
            new("tipo-orden", "Costo por tipo de orden (mes)", new[] { "Tipo de orden", "OT", "Costo" },
                new[] { "text", "int", "money" }, porTipo),
            new("especialidad", "Ejecución y horas hombre por especialidad (mes)",
                new[] { "Especialidad", "OT concluidas", "Días promedio", "Horas hombre" },
                new[] { "text", "int", "days", "hours" }, porEspecialidad),
            new("repetidas", "Equipos con 3 o más paradas en el mes", new[] { "Código", "Sub centro de costo", "Paradas", "Horas" },
                new[] { "text", "text", "int", "hours" }, repetidas),
            new("backlog-prioridad", "OT abiertas por prioridad y antigüedad (hoy)",
                new[] { "Prioridad", "0 a 7 días", "8 a 30 días", "Más de 30 días", "Total" },
                new[] { "text", "int", "int", "int", "int" }, porPrioridad),
        };

        if (!dispMes.ContainsKey(DashboardContext.Idx(c.Mes)))
            c.Notas.Add("No hay lecturas de horómetro en el mes elegido: la disponibilidad no se puede calcular.");
        c.Notas.Add("Costos por fecha de proceso del material o de la mano de obra. Las horas hombre son el tiempo registrado por los responsables de las OT.");
        return new DashboardResponse("mantenimiento", "Mantenimiento", c.Periodo, c.Moneda, c.Plantas, kpis, graficos, tablas, c.Notas);
    }
}
