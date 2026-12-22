using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DeleteDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.CreateDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetDocumentoCompraByKey;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetDocumentosCompraPaginated;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.UpdateDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.CreateDocumentoCompraDetalle;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.DeleteDocumentoCompraDetalle;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.UpdateDocumentoCompraDetalle;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.EliminarAsientoDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.GenerarAsientoDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetCancelacionesDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarReferenciaDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.AgregarGuiaTransporte;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.QuitarGuiaTransporte;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.GetGuiasPendientesTransporte;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.GetGuiasTransporteDocumento;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.GetDocumentosAsientoMultiple;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.GenerarAsientoMultiple;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetOrdenPendienteDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarDetraccionDocumentoCompra;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetDocumentoCompraImpresion;
using MediatR;

namespace Cepheus.API.Endpoints.Contabilidad.Transacciones
{
    public static class DocumentosCompraEndpoints
    {
        public static void MapDocumentosCompraEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/contabilidad/transacciones/documentos-compra")
                .WithTags("Documentos de compra (Contabilidad)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateDocumentoCompraCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created(
                    $"/api/contabilidad/transacciones/documentos-compra/{result.ComprobantePagoCode}/{result.ProveedorCode}/{result.NumeroDocumento}",
                    result);
            })
            .WithName("CreateDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.CREATE");

            // Orden de compra (activo fijo) / orden de servicio (planta OF) con sus líneas pendientes de facturar.
            group.MapGet("/ordenes-pendientes", async (string procedencia, string plantaCode, string code, DateOnly? fecha, ISender sender) =>
                Results.Ok(await sender.Send(new GetOrdenPendienteDocumentoCompraQuery(procedencia, plantaCode, code, fecha))))
            .WithName("GetOrdenPendienteDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.CREATE");

            // Asientos M (legacy: w_com_reg_asientos_multiples). Rutas fijas, antes de las de clave.
            group.MapGet("/asientos-multiples", async (DateTime desde, DateTime hasta, string? proveedorCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetDocumentosAsientoMultipleQuery(desde, hasta, proveedorCode))))
            .WithName("GetDocumentosAsientoMultiple")
            .RequireAuthorization("DOCUMENTOSCOMPRA.ASIENTO");

            group.MapPost("/asientos-multiples", async (GenerarAsientoMultipleCommand command, ISender sender) =>
                Results.Ok(await sender.Send(command)))
            .WithName("GenerarAsientoMultiple")
            .RequireAuthorization("DOCUMENTOSCOMPRA.ASIENTO");

            group.MapGet("/paged", async ([AsParameters] GetDocumentosCompraPaginatedQuery query, ISender sender) =>
                Results.Ok(await sender.Send(query)))
            .WithName("GetDocumentosCompraPagedQueryString")
            .RequireAuthorization("DOCUMENTOSCOMPRA.VIEW");

            group.MapPost("/paged/body", async (GetDocumentosCompraPaginatedQuery query, ISender sender) =>
                Results.Ok(await sender.Send(query)))
            .WithName("GetDocumentosCompraPagedBody")
            .RequireAuthorization("DOCUMENTOSCOMPRA.VIEW");

            group.MapGet("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, ISender sender) =>
                Results.Ok(await sender.Send(new GetDocumentoCompraByKeyQuery(comprobantePagoCode, proveedorCode, numeroDocumento))))
            .WithName("GetDocumentoCompraByKey")
            .RequireAuthorization("DOCUMENTOSCOMPRA.VIEW");

            group.MapPut("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento,
                UpdateDocumentoCompraCommand command, ISender sender) =>
            {
                if (!string.Equals(comprobantePagoCode, command.ComprobantePagoCode, StringComparison.OrdinalIgnoreCase)
                    || !string.Equals(proveedorCode, command.ProveedorCode, StringComparison.OrdinalIgnoreCase)
                    || !string.Equals(numeroDocumento, command.NumeroDocumento, StringComparison.Ordinal))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }
                return Results.Ok(await sender.Send(command));
            })
            .WithName("UpdateDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.UPDATE");

            group.MapGet("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/impresion", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, ISender sender) =>
                Results.Ok(await sender.Send(new GetDocumentoCompraImpresionQuery(comprobantePagoCode, proveedorCode, numeroDocumento))))
            .WithName("GetDocumentoCompraImpresion")
            .RequireAuthorization("DOCUMENTOSCOMPRA.PRINT");

            // Legacy: botón Detracción (permiso 'O'); se puede usar aun con el asiento generado.
            group.MapPut("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/detraccion", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento,
                ActualizarDetraccionDocumentoCompraCommand command, ISender sender) =>
            {
                if (!KeyMatches(comprobantePagoCode, proveedorCode, numeroDocumento,
                        command.ComprobantePagoCode, command.ProveedorCode, command.NumeroDocumento))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }
                return Results.Ok(await sender.Send(command));
            })
            .WithName("ActualizarDetraccionDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.ASIENTO");

            group.MapDelete("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, ISender sender) =>
            {
                await sender.Send(new DeleteDocumentoCompraCommand(comprobantePagoCode, proveedorCode, numeroDocumento));
                return Results.NoContent();
            })
            .WithName("DeleteDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.DELETE");

            group.MapPost("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/detalles", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento,
                CreateDocumentoCompraDetalleCommand command, ISender sender) =>
            {
                if (!KeyMatches(comprobantePagoCode, proveedorCode, numeroDocumento,
                        command.ComprobantePagoCode, command.ProveedorCode, command.NumeroDocumento))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }
                return Results.Ok(await sender.Send(command));
            })
            .WithName("CreateDocumentoCompraDetalle")
            .RequireAuthorization("DOCUMENTOSCOMPRA.UPDATE");

            group.MapPut("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/detalles/{item:int}", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, int item,
                UpdateDocumentoCompraDetalleCommand command, ISender sender) =>
            {
                if (!KeyMatches(comprobantePagoCode, proveedorCode, numeroDocumento,
                        command.ComprobantePagoCode, command.ProveedorCode, command.NumeroDocumento)
                    || item != command.ItemNumber)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }
                return Results.Ok(await sender.Send(command));
            })
            .WithName("UpdateDocumentoCompraDetalle")
            .RequireAuthorization("DOCUMENTOSCOMPRA.UPDATE");

            group.MapDelete("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/detalles/{item:int}", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, int item, ISender sender) =>
                Results.Ok(await sender.Send(
                    new DeleteDocumentoCompraDetalleCommand(comprobantePagoCode, proveedorCode, numeroDocumento, item))))
            .WithName("DeleteDocumentoCompraDetalle")
            .RequireAuthorization("DOCUMENTOSCOMPRA.UPDATE");

            group.MapGet("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/cancelaciones", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, ISender sender) =>
                Results.Ok(await sender.Send(new GetCancelacionesDocumentoCompraQuery(comprobantePagoCode, proveedorCode, numeroDocumento))))
            .WithName("GetCancelacionesDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.VIEW");

            // «M.Referencia»: en una nota de débito solo se corrige el documento de referencia.
            group.MapPut("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/referencia", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento,
                ActualizarReferenciaDocumentoCompraBody body, ISender sender) =>
            {
                await sender.Send(new ActualizarReferenciaDocumentoCompraCommand(
                    comprobantePagoCode, proveedorCode, numeroDocumento, body.TipoReferencia, body.NumeroReferencia));
                return Results.NoContent();
            })
            .WithName("ActualizarReferenciaDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.UPDATE");

            // Asiento de provisión del documento (botón «Asientos» del legacy).
            group.MapPost("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/asiento", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento,
                GenerarAsientoDocumentoCompraBody body, ISender sender) =>
                Results.Ok(await sender.Send(new GenerarAsientoDocumentoCompraCommand(
                    comprobantePagoCode, proveedorCode, numeroDocumento, body.Anio, body.Mes))))
            .WithName("GenerarAsientoDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.ASIENTO");

            group.MapDelete("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/asiento", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, ISender sender) =>
                Results.Ok(await sender.Send(new EliminarAsientoDocumentoCompraCommand(comprobantePagoCode, proveedorCode, numeroDocumento))))
            .WithName("EliminarAsientoDocumentoCompra")
            .RequireAuthorization("DOCUMENTOSCOMPRA.ASIENTO");

            // Transporte (botón «Transportistas» del legacy): guías de venta del transportista.
            group.MapGet("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/transporte/pendientes", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento,
                DateTime? desde, DateTime? hasta, ISender sender) =>
                Results.Ok(await sender.Send(new GetGuiasPendientesTransporteQuery(
                    comprobantePagoCode, proveedorCode, numeroDocumento, desde, hasta))))
            .WithName("GetGuiasPendientesTransporte")
            .RequireAuthorization("DOCUMENTOSCOMPRA.VIEW");

            group.MapGet("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/transporte", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, ISender sender) =>
                Results.Ok(await sender.Send(new GetGuiasTransporteDocumentoQuery(
                    comprobantePagoCode, proveedorCode, numeroDocumento))))
            .WithName("GetGuiasTransporteDocumento")
            .RequireAuthorization("DOCUMENTOSCOMPRA.VIEW");

            group.MapPost("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/transporte/{guiaNumber}", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, string guiaNumber, ISender sender) =>
                Results.Ok(await sender.Send(new AgregarGuiaTransporteCommand(
                    comprobantePagoCode, proveedorCode, numeroDocumento, guiaNumber))))
            .WithName("AgregarGuiaTransporte")
            .RequireAuthorization("DOCUMENTOSCOMPRA.UPDATE");

            group.MapDelete("/{comprobantePagoCode}/{proveedorCode}/{numeroDocumento}/transporte/{guiaNumber}", async (
                string comprobantePagoCode, string proveedorCode, string numeroDocumento, string guiaNumber, ISender sender) =>
                Results.Ok(await sender.Send(new QuitarGuiaTransporteCommand(
                    comprobantePagoCode, proveedorCode, numeroDocumento, guiaNumber))))
            .WithName("QuitarGuiaTransporte")
            .RequireAuthorization("DOCUMENTOSCOMPRA.UPDATE");
        }

        private static bool KeyMatches(
            string routeTdo, string routePrv, string routeNumero,
            string bodyTdo, string bodyPrv, string bodyNumero)
            => string.Equals(routeTdo, bodyTdo, StringComparison.OrdinalIgnoreCase)
               && string.Equals(routePrv, bodyPrv, StringComparison.OrdinalIgnoreCase)
               && string.Equals(routeNumero, bodyNumero, StringComparison.Ordinal);
    }

    public record GenerarAsientoDocumentoCompraBody(string Anio, string Mes);

    public record ActualizarReferenciaDocumentoCompraBody(string TipoReferencia, string NumeroReferencia);
}
