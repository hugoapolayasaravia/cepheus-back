using Cepheus.Application.Features.Mantenimiento.Reportes.HorometroCalendario.GetReporteHorometroCalendario;
using Cepheus.Application.Features.Mantenimiento.Reportes.UnidadesDia.GetReporteUnidadesDia;
using Cepheus.Application.Features.Mantenimiento.Reportes.OrdenesTrabajo;
using Microsoft.AspNetCore.Authorization;
using MediatR;

namespace Cepheus.API.Endpoints.Mantenimiento.Reportes;

public static class ReportesMantenimientoEndpoints
{
    public static void MapReportesMantenimientoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/mantenimiento/reportes")
            .WithTags("Reportes (Mantenimiento)")
            .RequireAuthorization();

        // Unidades del día para captura de horómetro y paradas. centroCostoCode/plantaCode: omitir = todos.
        group.MapGet("/unidades-dia", async (
            string? centroCostoCode, string? plantaCode, DateTime fecha, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteUnidadesDiaQuery(centroCostoCode, plantaCode, fecha))))
        .WithName("GetReporteUnidadesDia")
        .RequireAuthorization("REPORTEUNIDADESDIA.VIEW");

        // Calendario de lecturas de horómetro por unidad en un rango de fechas.
        group.MapGet("/horometro-calendario", async (
            string? centroCostoCode, string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteHorometroCalendarioQuery(
                    centroCostoCode, plantaCode, fechaDesde, fechaHasta))))
        .WithName("GetReporteHorometroCalendario")
        .RequireAuthorization("REPORTEHOROMETROCALENDARIO.VIEW");

        // ------------------------------------------------------------ reportes de órdenes de trabajo (legacy rptlogistica)
        // plantaCode / filtros: omitir o "T" = todos.
        group.MapGet("/programa-diario", async (string? plantaCode, DateTime fecha, string? responsableCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetProgramaDiarioQuery(plantaCode, fecha, responsableCode))))
        .WithName("GetReporteProgramaDiario").RequireAuthorization("REPORTEPROGRAMAOT.VIEW");

        group.MapGet("/ordenes-trabajo", async (
            string? plantaCode, string? equipo, string? responsableCode, string? estado, string? subCentroCostoCode,
            DateTime fechaDesde, DateTime fechaHasta, string? prioridadCode, string? oportunidadCode, string? tipoOrdenCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetReporteOtQuery(plantaCode, equipo, responsableCode, estado, subCentroCostoCode,
                fechaDesde, fechaHasta, prioridadCode, oportunidadCode, tipoOrdenCode))))
        .WithName("GetReporteOrdenesTrabajo").RequireAuthorization("REPORTEOT.VIEW");

        group.MapGet("/ot-valorizados", async (string? plantaCode, string? equipo, string? estado, DateTime fechaDesde, DateTime fechaHasta, ISender sender) =>
            Results.Ok(await sender.Send(new GetOtValorizadosQuery(plantaCode, equipo, estado, fechaDesde, fechaHasta))))
        .WithName("GetReporteOtValorizados").RequireAuthorization("REPORTEOTVALORIZADOS.VIEW");

        // Mismos datos para los 3 reportes de tiempo de tarea; cambia el permiso y la forma de agrupar en pantalla.
        group.MapGet("/tiempo-trabajo", async (string? plantaCode, string? trabajadorCode, DateTime fechaDesde, DateTime fechaHasta, ISender sender) =>
            Results.Ok(await sender.Send(new GetTiempoTareaQuery(plantaCode, trabajadorCode, fechaDesde, fechaHasta))))
        .WithName("GetReporteTiempoTrabajo").RequireAuthorization("REPORTETIEMPOTRABAJO.VIEW");

        group.MapGet("/tiempo-subcentro", async (string? plantaCode, string? trabajadorCode, DateTime fechaDesde, DateTime fechaHasta, ISender sender) =>
            Results.Ok(await sender.Send(new GetTiempoTareaQuery(plantaCode, trabajadorCode, fechaDesde, fechaHasta))))
        .WithName("GetReporteTiempoSubCentro").RequireAuthorization("REPORTETIEMPOSUBCC.VIEW");

        group.MapGet("/tareas-subcentro", async (string? plantaCode, string? trabajadorCode, DateTime fechaDesde, DateTime fechaHasta, ISender sender) =>
            Results.Ok(await sender.Send(new GetTiempoTareaQuery(plantaCode, trabajadorCode, fechaDesde, fechaHasta))))
        .WithName("GetReporteTareasSubCentro").RequireAuthorization("REPORTETAREASSUBCC.VIEW");

        group.MapGet("/herramientas-pendientes", async (string? plantaCode, string? trabajadorCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetHerramientasPendientesQuery(plantaCode, trabajadorCode))))
        .WithName("GetReporteHerramientasPendientes").RequireAuthorization("REPORTEHERRAMPEND.VIEW");

        group.MapGet("/horas-trabajadas", async (
            string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? centroCostoCode,
            string? subCentroCostoCode, string? trabajadorCode, string? areaCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetHorasTrabajadasQuery(plantaCode, fechaDesde, fechaHasta, centroCostoCode,
                subCentroCostoCode, trabajadorCode, areaCode))))
        .WithName("GetReporteHorasTrabajadas").RequireAuthorization("REPORTEHORASTRAB.VIEW");

        // Excel de cualquiera de los 8: reporte = programa | ot | valorizados | tiempo-trabajo | tiempo-subcentro |
        // tareas-subcentro | herramientas | horas. El permiso EXPORT_EXCEL se valida según el reporte pedido.
        group.MapGet("/excel/{reporte}", async (
            string reporte, string? vista, string? plantaCode, DateTime? fecha, DateTime? fechaDesde, DateTime? fechaHasta,
            string? responsableCode, string? equipo, string? estado, string? subCentroCostoCode, string? prioridadCode,
            string? oportunidadCode, string? tipoOrdenCode, string? trabajadorCode, string? centroCostoCode, string? areaCode,
            ISender sender, IAuthorizationService auth, HttpContext http) =>
        {
            var permiso = reporte.Trim().ToLowerInvariant() switch
            {
                "programa" => "REPORTEPROGRAMAOT.EXPORT_EXCEL",
                "ot" => "REPORTEOT.EXPORT_EXCEL",
                "valorizados" => "REPORTEOTVALORIZADOS.EXPORT_EXCEL",
                "tiempo-trabajo" => "REPORTETIEMPOTRABAJO.EXPORT_EXCEL",
                "tiempo-subcentro" => "REPORTETIEMPOSUBCC.EXPORT_EXCEL",
                "tareas-subcentro" => "REPORTETAREASSUBCC.EXPORT_EXCEL",
                "herramientas" => "REPORTEHERRAMPEND.EXPORT_EXCEL",
                "horas" => "REPORTEHORASTRAB.EXPORT_EXCEL",
                _ => null
            };
            if (permiso is null) return Results.NotFound();
            var ok = await auth.AuthorizeAsync(http.User, null, permiso);
            if (!ok.Succeeded) return Results.Forbid();

            var file = await sender.Send(new ExportReporteMantenimientoQuery(reporte, vista, plantaCode, fecha, fechaDesde, fechaHasta,
                responsableCode, equipo, estado, subCentroCostoCode, prioridadCode, oportunidadCode, tipoOrdenCode,
                trabajadorCode, centroCostoCode, areaCode));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteMantenimiento");
    }
}
