using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.AnularChequeMixto;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.CreateChequeMixto;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GenerarAsientoChequeMixto;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetChequeMixtoByCode;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetChequeMixtoVentasPendientes;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.SetChequeMixtoDocumentos;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.UpdateChequeMixto;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.GetPagosProveedorPaginated;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.MarcarImpresionPagoProveedor;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;

namespace Cepheus.API.Endpoints.Contabilidad.Transacciones
{
    /// <summary>
    /// Legacy w_com_reg_cheques_mixtos. Reutiliza la operación de Pagos a Proveedores con Tipo = Mixtos: los documentos
    /// de compra viajan por /documentos-pendientes de pagos-proveedor; los de venta por /ventas-pendientes.
    /// </summary>
    public static class ChequesMixtosEndpoints
    {
        public static void MapChequesMixtosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/contabilidad/transacciones/cheques-mixtos")
                .WithTags("Cheques clientes-proveedores")
                .RequireAuthorization();

            // Legacy com_con_documentos_mixtos (parte de venta).
            group.MapGet("/ventas-pendientes", async (string proveedorCode, ISender sender) =>
            {
                var result = await sender.Send(new GetChequeMixtoVentasPendientesQuery(proveedorCode));
                return Results.Ok(result);
            })
            .WithName("GetChequeMixtoVentasPendientes")
            .RequireAuthorization("CHEQUESMIXTOS.VIEW");

            group.MapPost("/", async (CreateChequeMixtoCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/contabilidad/transacciones/cheques-mixtos/{result.Cheque.Code}", result);
            })
            .WithName("CreateChequeMixto")
            .RequireAuthorization("CHEQUESMIXTOS.CREATE");

            group.MapGet("/paged", async ([AsParameters] GetPagosProveedorPaginatedQuery query, ISender sender) =>
            {
                query.Tipo = TipoPagoProveedor.Mixtos;
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetChequesMixtosPaged")
            .RequireAuthorization("CHEQUESMIXTOS.VIEW");

            group.MapGet("/{code}", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new GetChequeMixtoByCodeQuery(code));
                return Results.Ok(result);
            })
            .WithName("GetChequeMixtoByCode")
            .RequireAuthorization("CHEQUESMIXTOS.VIEW");

            group.MapPut("/{code}", async (string code, UpdateChequeMixtoCommand command, ISender sender) =>
            {
                if (!string.Equals(code, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateChequeMixto")
            .RequireAuthorization("CHEQUESMIXTOS.UPDATE");

            group.MapPut("/{code}/documentos", async (string code, SetChequeMixtoDocumentosCommand command, ISender sender) =>
            {
                if (!string.Equals(code, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("SetChequeMixtoDocumentos")
            .RequireAuthorization("CHEQUESMIXTOS.UPDATE");

            group.MapPost("/{code}/asiento", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new GenerarAsientoChequeMixtoCommand(code));
                return Results.Ok(result);
            })
            .WithName("GenerarAsientoChequeMixto")
            .RequireAuthorization("CHEQUESMIXTOS.UPDATE");

            group.MapPost("/{code}/anulacion", async (string code, AnularChequeMixtoBody body, ISender sender) =>
            {
                var result = await sender.Send(new AnularChequeMixtoCommand(
                    code, body.AnularOperacion, body.AnularAsiento, body.LiberarCheque));
                return Results.Ok(result);
            })
            .WithName("AnularChequeMixto")
            .RequireAuthorization("CHEQUESMIXTOS.UPDATE");

            // Legacy w_com_rep_cheques: registra la impresión (misma regla que Pagos a Proveedores).
            group.MapPost("/{code}/impresion", async (string code, MarcarImpresionMixtoBody body, ISender sender) =>
            {
                await sender.Send(new MarcarImpresionPagoProveedorCommand(code, body.Tipo));
                var result = await sender.Send(new GetChequeMixtoByCodeQuery(code));
                return Results.Ok(result);
            })
            .WithName("MarcarImpresionChequeMixto")
            .RequireAuthorization("CHEQUESMIXTOS.UPDATE");
        }
    }

    public record AnularChequeMixtoBody(bool AnularOperacion, bool AnularAsiento, bool LiberarCheque);

    public record MarcarImpresionMixtoBody(string Tipo);
}
