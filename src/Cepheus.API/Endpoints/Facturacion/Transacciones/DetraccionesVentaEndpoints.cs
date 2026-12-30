using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.ExportDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.AddDetraccionVentaDocumento;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.AnularDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.CargarDatosDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.CreateDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GenerarArchivoDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GenerarCorrelativosDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GetDetraccionesVentaPaginated;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GetDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.RemoveDetraccionVentaDocumento;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.UpdateDetraccionVenta;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.UpdateDetraccionVentaDocumento;
using MediatR;

namespace Cepheus.API.Endpoints.Facturacion.Transacciones
{
    /// <summary>
    /// Detracción de venta (legacy w_reg_detraccion): lotes de facturas de venta sujetas a detracción.
    /// Flujo: crear lote (carga las facturas del rango y series) -> ajustar líneas -> generar archivo de texto
    /// (Pendiente a Procesado) -> crear correlativos (asigna documento y monto de banco a cada factura).
    /// </summary>
    public static class DetraccionesVentaEndpoints
    {
        private const string Route = "/api/facturacion/transacciones/detracciones-venta";

        public record UpdateDetraccionVentaBody(DateTime StartDate, DateTime EndDate, string? Series1, string? Series2);
        public record AddDocumentoBody(string DocumentNumber, decimal? Amount);
        public record UpdateDocumentoBody(decimal Amount);
        public record CorrelativosBody(DateTime PaymentDate, string FirstDocument);

        public static void MapDetraccionesVentaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup(Route)
                .WithTags("Detracción de venta (Facturación)")
                .RequireAuthorization();

            group.MapGet("/paged", async ([AsParameters] GetDetraccionesVentaPaginatedQuery query, ISender sender) =>
                Results.Ok(await sender.Send(query)))
            .WithName("GetDetraccionesVentaPagedQueryString")
            .RequireAuthorization("DETRACCIONESVENTA.VIEW");

            group.MapPost("/paged/body", async (GetDetraccionesVentaPaginatedQuery query, ISender sender) =>
                Results.Ok(await sender.Send(query)))
            .WithName("GetDetraccionesVentaPagedBody")
            .RequireAuthorization("DETRACCIONESVENTA.VIEW");

            group.MapGet("/{year}/{lot}", async (string year, string lot, ISender sender) =>
                Results.Ok(await sender.Send(new GetDetraccionVentaQuery(year, lot))))
            .WithName("GetDetraccionVenta")
            .RequireAuthorization("DETRACCIONESVENTA.VIEW");

            group.MapPost("/", async (CreateDetraccionVentaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"{Route}/{result.Year}/{result.LotNumber}", result);
            })
            .WithName("CreateDetraccionVenta")
            .RequireAuthorization("DETRACCIONESVENTA.CREATE");

            group.MapPut("/{year}/{lot}", async (string year, string lot, UpdateDetraccionVentaBody body, ISender sender) =>
                Results.Ok(await sender.Send(new UpdateDetraccionVentaCommand(
                    year, lot, body.StartDate, body.EndDate, body.Series1, body.Series2))))
            .WithName("UpdateDetraccionVenta")
            .RequireAuthorization("DETRACCIONESVENTA.UPDATE");

            group.MapPost("/{year}/{lot}/cargar-datos", async (string year, string lot, ISender sender) =>
                Results.Ok(await sender.Send(new CargarDatosDetraccionVentaCommand(year, lot))))
            .WithName("CargarDatosDetraccionVenta")
            .RequireAuthorization("DETRACCIONESVENTA.UPDATE");

            group.MapDelete("/{year}/{lot}", async (string year, string lot, ISender sender) =>
            {
                await sender.Send(new AnularDetraccionVentaCommand(year, lot));
                return Results.NoContent();
            })
            .WithName("AnularDetraccionVenta")
            .RequireAuthorization("DETRACCIONESVENTA.ANULAR");

            group.MapPost("/{year}/{lot}/documentos", async (string year, string lot, AddDocumentoBody body, ISender sender) =>
                Results.Ok(await sender.Send(new AddDetraccionVentaDocumentoCommand(year, lot, body.DocumentNumber, body.Amount))))
            .WithName("AddDetraccionVentaDocumento")
            .RequireAuthorization("DETRACCIONESVENTA.UPDATE");

            group.MapPut("/{year}/{lot}/documentos/{line:int}", async (
                string year, string lot, int line, UpdateDocumentoBody body, ISender sender) =>
                Results.Ok(await sender.Send(new UpdateDetraccionVentaDocumentoCommand(year, lot, line, body.Amount))))
            .WithName("UpdateDetraccionVentaDocumento")
            .RequireAuthorization("DETRACCIONESVENTA.UPDATE");

            group.MapDelete("/{year}/{lot}/documentos/{line:int}", async (string year, string lot, int line, ISender sender) =>
                Results.Ok(await sender.Send(new RemoveDetraccionVentaDocumentoCommand(year, lot, line))))
            .WithName("RemoveDetraccionVentaDocumento")
            .RequireAuthorization("DETRACCIONESVENTA.UPDATE");

            group.MapGet("/{year}/{lot}/export/excel", async (string year, string lot, ISender sender) =>
            {
                var file = await sender.Send(new ExportDetraccionVentaQuery(year, lot));
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportDetraccionVentaExcel")
            .RequireAuthorization("DETRACCIONESVENTA.VIEW");

            group.MapPost("/{year}/{lot}/archivo-texto", async (string year, string lot, ISender sender) =>
            {
                var file = await sender.Send(new GenerarArchivoDetraccionVentaCommand(year, lot));
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("GenerarArchivoDetraccionVenta")
            .RequireAuthorization("DETRACCIONESVENTA.GENERAR");

            group.MapPost("/{year}/{lot}/correlativos", async (string year, string lot, CorrelativosBody body, ISender sender) =>
                Results.Ok(await sender.Send(new GenerarCorrelativosDetraccionVentaCommand(
                    year, lot, body.PaymentDate, body.FirstDocument))))
            .WithName("GenerarCorrelativosDetraccionVenta")
            .RequireAuthorization("DETRACCIONESVENTA.CORRELATIVOS");
        }
    }
}
