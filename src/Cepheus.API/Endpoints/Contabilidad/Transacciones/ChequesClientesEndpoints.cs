using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.AnularChequeMixto;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.CreateChequeCliente;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GenerarAsientoChequeMixto;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetChequeMixtoByCode;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetChequeMixtoVentasPendientes;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetProveedorDeCliente;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.SetChequeMixtoDocumentos;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.UpdateChequeMixto;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.GetPagosProveedorPaginated;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.MarcarImpresionPagoProveedor;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;

namespace Cepheus.API.Endpoints.Contabilidad.Transacciones
{
    /// <summary>
    /// Legacy w_com_reg_cheques_clientes. Operación de Pagos a Proveedores con Tipo = Clientes; comparte los comandos de
    /// documentos, asiento, anulación y edición con Cheques Clientes-Proveedores. Los documentos de compra se piden a
    /// pagos-proveedor/documentos-pendientes con el proveedor del cliente.
    /// </summary>
    public static class ChequesClientesEndpoints
    {
        public static void MapChequesClientesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/contabilidad/transacciones/cheques-clientes")
                .WithTags("Cheques clientes")
                .RequireAuthorization();

            group.MapGet("/proveedor-de-cliente", async (string clienteCode, ISender sender) =>
            {
                var result = await sender.Send(new GetProveedorDeClienteQuery(clienteCode));
                return Results.Ok(result);
            })
            .WithName("GetProveedorDeCliente")
            .RequireAuthorization("CHEQUESCLIENTES.VIEW");

            // Legacy com_con_documentos_clientes (parte de venta).
            group.MapGet("/ventas-pendientes", async (string clienteCode, ISender sender) =>
            {
                var result = await sender.Send(new GetChequeMixtoVentasPendientesQuery(string.Empty, clienteCode));
                return Results.Ok(result);
            })
            .WithName("GetChequeClienteVentasPendientes")
            .RequireAuthorization("CHEQUESCLIENTES.VIEW");

            group.MapPost("/", async (CreateChequeClienteCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/contabilidad/transacciones/cheques-clientes/{result.Cheque.Code}", result);
            })
            .WithName("CreateChequeCliente")
            .RequireAuthorization("CHEQUESCLIENTES.CREATE");

            // Legacy com_con_cheques_clientes.
            group.MapGet("/paged", async ([AsParameters] GetPagosProveedorPaginatedQuery query, ISender sender) =>
            {
                query.Tipo = TipoPagoProveedor.Clientes;
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetChequesClientesPaged")
            .RequireAuthorization("CHEQUESCLIENTES.VIEW");

            group.MapGet("/{code}", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new GetChequeMixtoByCodeQuery(code));
                return Results.Ok(result);
            })
            .WithName("GetChequeClienteByCode")
            .RequireAuthorization("CHEQUESCLIENTES.VIEW");

            group.MapPut("/{code}", async (string code, UpdateChequeMixtoCommand command, ISender sender) =>
            {
                if (!string.Equals(code, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateChequeCliente")
            .RequireAuthorization("CHEQUESCLIENTES.UPDATE");

            group.MapPut("/{code}/documentos", async (string code, SetChequeMixtoDocumentosCommand command, ISender sender) =>
            {
                if (!string.Equals(code, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("SetChequeClienteDocumentos")
            .RequireAuthorization("CHEQUESCLIENTES.UPDATE");

            group.MapPost("/{code}/asiento", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new GenerarAsientoChequeMixtoCommand(code));
                return Results.Ok(result);
            })
            .WithName("GenerarAsientoChequeCliente")
            .RequireAuthorization("CHEQUESCLIENTES.UPDATE");

            group.MapPost("/{code}/anulacion", async (string code, AnularChequeMixtoBody body, ISender sender) =>
            {
                var result = await sender.Send(new AnularChequeMixtoCommand(
                    code, body.AnularOperacion, body.AnularAsiento, body.LiberarCheque));
                return Results.Ok(result);
            })
            .WithName("AnularChequeCliente")
            .RequireAuthorization("CHEQUESCLIENTES.UPDATE");

            group.MapPost("/{code}/impresion", async (string code, MarcarImpresionMixtoBody body, ISender sender) =>
            {
                await sender.Send(new MarcarImpresionPagoProveedorCommand(code, body.Tipo));
                var result = await sender.Send(new GetChequeMixtoByCodeQuery(code));
                return Results.Ok(result);
            })
            .WithName("MarcarImpresionChequeCliente")
            .RequireAuthorization("CHEQUESCLIENTES.UPDATE");
        }
    }
}
