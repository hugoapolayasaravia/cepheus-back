using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Reportes.OrdenesTrabajo;

/// <summary>Excel de los 8 reportes de Mantenimiento; reutiliza las mismas consultas de la pantalla.</summary>
public sealed class ExportReporteMantenimientoHandler : IRequestHandler<ExportReporteMantenimientoQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteMantenimientoHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender; _exportService = exportService; _reportSettings = reportSettings; _currentUser = currentUser;
    }

    private static string D(DateTime d) => d.ToString("dd/MM/yyyy");

    public async Task<ExportFileResponse> Handle(ExportReporteMantenimientoQuery r, CancellationToken ct)
    {
        var hoy = DateTime.Today;
        var desde = r.FechaDesde ?? new DateTime(hoy.Year, hoy.Month, 1);
        var hasta = r.FechaHasta ?? hoy;
        var filtros = new List<string> { $"Almacén/Planta {(string.IsNullOrWhiteSpace(r.PlantaCode) ? "Todas" : r.PlantaCode)}" };
        string titulo, archivo;
        string[] cab;
        List<object?[]> filas;

        switch ((r.Reporte ?? "").Trim().ToLowerInvariant())
        {
            case "programa":
            {
                var f = r.Fecha ?? hoy;
                var datos = await _sender.Send(new GetProgramaDiarioQuery(r.PlantaCode, f, r.ResponsableCode), ct);
                titulo = "Programa diario de mantenimiento"; archivo = "programa_diario_mantenimiento";
                filtros.Add($"Fecha {D(f)}");
                cab = new[] { "Planta", "OT", "Actividad", "F. OT", "Sub centro costo", "Responsable", "Nombres", "Horas", "Equipo", "Observaciones" };
                filas = datos.Select(x => new object?[] { x.PlantaCode, x.OtCode, x.Actividad, D(x.FechaOt), $"{x.SubCentroCode} {x.SubCentroName}",
                    x.TrabajadorCode, x.TrabajadorName, x.Tiempo, $"{x.EquipoCode} {x.EquipoName}", x.Observaciones }).ToList();
                break;
            }
            case "ot":
            {
                var datos = await _sender.Send(new GetReporteOtQuery(r.PlantaCode, r.Equipo, r.ResponsableCode, r.Estado,
                    r.SubCentroCostoCode, desde, hasta, r.PrioridadCode, r.OportunidadCode, r.TipoOrdenCode), ct);
                titulo = "Consulta de órdenes de trabajo"; archivo = "ordenes_trabajo";
                filtros.Add($"Del {D(desde)} al {D(hasta)}");
                cab = new[] { "Fecha", "Planta", "OT", "Descripción", "Actividad", "Equipo", "Sub centro costo", "Estado", "Responsable" };
                filas = datos.Select(x => new object?[] { D(x.Fecha), x.PlantaCode, x.OtCode, x.Descripcion, x.Actividad,
                    $"{x.EquipoCode} {x.EquipoName}", $"{x.SubCentroCode} {x.SubCentroName}", x.Estado, x.ResponsableName }).ToList();
                break;
            }
            case "valorizados":
            {
                var datos = await _sender.Send(new GetOtValorizadosQuery(r.PlantaCode, r.Equipo, r.Estado, desde, hasta), ct);
                var detalle = string.Equals(r.Vista?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
                titulo = "OT valorizadas"; archivo = detalle ? "ot_valorizadas_detalle" : "ot_valorizadas_resumen";
                filtros.Add($"Del {D(desde)} al {D(hasta)}");
                filtros.Add(detalle ? "Detalle" : "Resumen");
                if (detalle)
                {
                    cab = new[] { "Planta", "OT", "Descripción", "Estado", "Equipo", "Sub centro costo", "Tipo", "Fecha", "Detalle", "Cantidad", "Unitario", "Total S/" };
                    filas = datos.Select(x => new object?[] { x.PlantaCode, x.OtCode, x.Descripcion, x.Estado, $"{x.EquipoCode} {x.EquipoName}",
                        $"{x.SubCentroCode} {x.SubCentroName}", x.Tipo, D(x.Fecha), x.Detalle, x.Cantidad, x.Unitario, x.Total }).ToList();
                }
                else
                {
                    cab = new[] { "Planta", "OT", "Descripción", "Estado", "Equipo", "Sub centro costo", "Mano de obra", "Materiales", "Servicios", "Total S/" };
                    filas = datos.GroupBy(x => new { x.PlantaCode, x.OtCode, x.Descripcion, x.Estado, x.EquipoCode, x.EquipoName, x.SubCentroCode, x.SubCentroName })
                        .Select(g =>
                        {
                            var mo = g.Where(x => x.Tipo == "Mano de obra").Sum(x => x.Total);
                            var ma = g.Where(x => x.Tipo == "Material").Sum(x => x.Total);
                            var se = g.Where(x => x.Tipo == "Servicio").Sum(x => x.Total);
                            return new object?[] { g.Key.PlantaCode, g.Key.OtCode, g.Key.Descripcion, g.Key.Estado, $"{g.Key.EquipoCode} {g.Key.EquipoName}",
                                $"{g.Key.SubCentroCode} {g.Key.SubCentroName}", mo, ma, se, mo + ma + se };
                        }).ToList();
                }
                var tot = new object?[cab.Length]; tot[0] = "TOTAL GENERAL"; tot[^1] = datos.Sum(x => x.Total);
                filas.Add(tot);
                break;
            }
            case "tiempo-trabajo":
            case "tiempo-subcentro":
            {
                var datos = await _sender.Send(new GetTiempoTareaQuery(r.PlantaCode, r.TrabajadorCode, desde, hasta), ct);
                filtros.Add($"Del {D(desde)} al {D(hasta)}");
                if ((r.Reporte ?? "").Trim().ToLowerInvariant() == "tiempo-trabajo")
                {
                    titulo = "Tiempo de tarea por trabajo"; archivo = "tiempo_tarea_trabajo";
                    cab = new[] { "Trabajador", "Nombre", "Fecha", "Planta", "OT", "Descripción", "Sub centro costo", "Equipo", "Horas" };
                    filas = datos.OrderBy(x => x.TrabajadorCode).ThenBy(x => x.Fecha).Select(x => new object?[] { x.TrabajadorCode, x.TrabajadorName, D(x.Fecha),
                        x.PlantaCode, x.OtCode, x.Descripcion, $"{x.SubCentroCode} {x.SubCentroName}", $"{x.EquipoCode} {x.EquipoName}", x.Tiempo }).ToList();
                }
                else
                {
                    titulo = "Tiempo de tarea por sub centro de costo"; archivo = "tiempo_tarea_subcentro";
                    cab = new[] { "Trabajador", "Nombre", "Sub centro costo", "Horas" };
                    filas = datos.GroupBy(x => new { x.TrabajadorCode, x.TrabajadorName, x.SubCentroCode, x.SubCentroName })
                        .OrderBy(g => g.Key.TrabajadorCode).ThenBy(g => g.Key.SubCentroCode)
                        .Select(g => new object?[] { g.Key.TrabajadorCode, g.Key.TrabajadorName, $"{g.Key.SubCentroCode} {g.Key.SubCentroName}", g.Sum(x => x.Tiempo) }).ToList();
                }
                var tot = new object?[cab.Length]; tot[0] = "TOTAL GENERAL"; tot[^1] = datos.Sum(x => x.Tiempo);
                filas.Add(tot);
                break;
            }
            case "tareas-subcentro":
            {
                var datos = await _sender.Send(new GetTiempoTareaQuery(r.PlantaCode, r.TrabajadorCode, desde, hasta), ct);
                titulo = "Tareas por sub centro de costo"; archivo = "tareas_subcentro";
                filtros.Add($"Del {D(desde)} al {D(hasta)}");
                var cols = datos.GroupBy(x => new { x.SubCentroCode, x.SubCentroName }).OrderBy(g => g.Key.SubCentroCode).Select(g => g.Key).ToList();
                cab = new[] { "Trabajador", "Nombre" }.Concat(cols.Select(c => $"{c.SubCentroCode} {c.SubCentroName}")).Concat(new[] { "Total" }).ToArray();
                filas = datos.GroupBy(x => new { x.TrabajadorCode, x.TrabajadorName }).OrderBy(g => g.Key.TrabajadorCode)
                    .Select(g =>
                    {
                        var v = new object?[cab.Length];
                        v[0] = g.Key.TrabajadorCode; v[1] = g.Key.TrabajadorName;
                        for (var i = 0; i < cols.Count; i++) v[2 + i] = g.Where(x => x.SubCentroCode == cols[i].SubCentroCode).Sum(x => x.Tiempo);
                        v[^1] = g.Sum(x => x.Tiempo);
                        return v;
                    }).ToList();
                var tot = new object?[cab.Length]; tot[0] = "TOTAL GENERAL";
                for (var i = 0; i < cols.Count; i++) tot[2 + i] = datos.Where(x => x.SubCentroCode == cols[i].SubCentroCode).Sum(x => x.Tiempo);
                tot[^1] = datos.Sum(x => x.Tiempo);
                filas.Add(tot);
                break;
            }
            case "herramientas":
            {
                var datos = await _sender.Send(new GetHerramientasPendientesQuery(r.PlantaCode, r.TrabajadorCode), ct);
                titulo = "Herramientas pendientes de devolución"; archivo = "herramientas_pendientes";
                cab = new[] { "Planta", "Vale", "Máquina/herramienta", "F. entrega", "Hora", "Cantidad", "Estado", "Trabajador", "Nombre", "OT" };
                filas = datos.Select(x => new object?[] { x.PlantaCode, x.ValeCode, $"{x.MaquinaCode} {x.MaquinaName}", D(x.Fecha), x.Hora,
                    x.Cantidad, x.Estado, x.TrabajadorCode, x.TrabajadorName, x.OtCode }).ToList();
                break;
            }
            case "horas":
            {
                var datos = await _sender.Send(new GetHorasTrabajadasQuery(r.PlantaCode, desde, hasta, r.CentroCostoCode,
                    r.SubCentroCostoCode, r.TrabajadorCode, r.AreaCode), ct);
                titulo = "Horas trabajadas"; archivo = "horas_trabajadas";
                filtros.Add($"Del {D(desde)} al {D(hasta)}");
                cab = new[] { "Planta", "Centro costo", "Sub centro costo", "OT", "Descripción", "Fecha", "Trabajador", "Nombre", "Área", "Horas", "Básico/h", "Costo S/" };
                filas = datos.Select(x => new object?[] { x.PlantaCode, $"{x.CentroCostoCode} {x.CentroCostoName}", $"{x.SubCentroCode} {x.SubCentroName}",
                    x.OtCode, x.OtDescripcion, D(x.Fecha), x.TrabajadorCode, x.TrabajadorName, x.AreaName, x.Tiempo, x.Basico, x.Costo }).ToList();
                var tot = new object?[cab.Length]; tot[0] = "TOTAL GENERAL"; tot[^3] = datos.Sum(x => x.Tiempo); tot[^1] = datos.Sum(x => x.Costo);
                filas.Add(tot);
                break;
            }
            default:
                throw new InvalidOperationException($"Reporte de mantenimiento desconocido: {r.Reporte}.");
        }

        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, titulo, archivo, cab, filas, filtros);
    }
}
