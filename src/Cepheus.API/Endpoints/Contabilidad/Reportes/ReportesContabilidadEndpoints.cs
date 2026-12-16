using Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.ExportReporteCancelacionesProveedores;
using Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.GetReporteCancelacionesProveedores;
using Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.ExportReporteDocumentosProveedores;
using Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.GetReporteDocumentosProveedores;
using Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.ExportReporteEstadoCuentaProveedores;
using Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.GetReporteEstadoCuentaProveedores;
using MediatR;

namespace Cepheus.API.Endpoints.Contabilidad.Reportes;

public static class ReportesContabilidadEndpoints
{
    public static void MapReportesContabilidadEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/contabilidad/reportes")
            .WithTags("Reportes (Contabilidad)")
            .RequireAuthorization();

        // Listado de cancelaciones a proveedores. Con "operacion" se ignoran los demás filtros; sin ella, las fechas son obligatorias.
        group.MapGet("/cancelaciones-proveedores", async (
            string? ruc, string? bancoCode, string? numeroCheque, string? numeroComprobanteRetencion,
            string? operacion, DateTime? fechaDesde, DateTime? fechaHasta, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteCancelacionesProveedoresQuery(
                    ruc, bancoCode, numeroCheque, numeroComprobanteRetencion, operacion, fechaDesde, fechaHasta))))
        .WithName("GetReporteCancelacionesProveedores")
        .RequireAuthorization("REPORTECANCELACIONESPRV.VIEW");

        group.MapGet("/cancelaciones-proveedores/export/excel", async (
            string? ruc, string? bancoCode, string? numeroCheque, string? numeroComprobanteRetencion,
            string? operacion, DateTime? fechaDesde, DateTime? fechaHasta, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteCancelacionesProveedoresQuery(
                ruc, bancoCode, numeroCheque, numeroComprobanteRetencion, operacion, fechaDesde, fechaHasta));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteCancelacionesProveedoresExcel")
        .RequireAuthorization("REPORTECANCELACIONESPRV.EXPORT_EXCEL");

        // Estado de cuenta de proveedores a una fecha de corte.
        group.MapGet("/estado-cuenta-proveedores", async (
            string? plantaCode, string? proveedorCode, DateTime fechaCorte, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteEstadoCuentaProveedoresQuery(plantaCode, proveedorCode, fechaCorte))))
        .WithName("GetReporteEstadoCuentaProveedores")
        .RequireAuthorization("REPORTEESTADOCUENTAPRV.VIEW");

        group.MapGet("/estado-cuenta-proveedores/export/excel", async (
            string? plantaCode, string? proveedorCode, DateTime fechaCorte, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteEstadoCuentaProveedoresQuery(plantaCode, proveedorCode, fechaCorte));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteEstadoCuentaProveedoresExcel")
        .RequireAuthorization("REPORTEESTADOCUENTAPRV.EXPORT_EXCEL");

        // Consulta de documentos de proveedores. origen: C Contabilidad, L Logística, J Caja chica, T Transportes; vacío = todos.
        group.MapGet("/documentos-proveedores", async (
            string? proveedorCode, string? origen, DateTime fechaDesde, DateTime fechaHasta, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteDocumentosProveedoresQuery(proveedorCode, origen, fechaDesde, fechaHasta))))
        .WithName("GetReporteDocumentosProveedores")
        .RequireAuthorization("REPORTEDOCUMENTOSPRV.VIEW");

        group.MapGet("/documentos-proveedores/export/excel", async (
            string? proveedorCode, string? origen, DateTime fechaDesde, DateTime fechaHasta, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteDocumentosProveedoresQuery(proveedorCode, origen, fechaDesde, fechaHasta));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteDocumentosProveedoresExcel")
        .RequireAuthorization("REPORTEDOCUMENTOSPRV.EXPORT_EXCEL");
    }
}
