using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.AnexarDetraccionesChequeVario;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.AnularChequeVario;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.CreateChequeVario;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.DesanexarDetraccionesChequeVario;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GenerarAsientoChequeVario;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GetDetraccionesDisponiblesChequeVario;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GetChequesVariosPaginated;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GetChequeVarioByCode;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.MarcarImpresionChequeVario;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.SetChequeVarioLineas;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.UpdateChequeVario;
using MediatR;

namespace Cepheus.API.Endpoints.Contabilidad.Transacciones
{
    public static class ChequesVariosEndpoints
    {
        public static void MapChequesVariosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/contabilidad/transacciones/cheques-varios")
                .WithTags("Cheques varios")
                .RequireAuthorization();

            group.MapPost("/", async (CreateChequeVarioCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/contabilidad/transacciones/cheques-varios/{result.Code}", result);
            })
            .WithName("CreateChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.CREATE");

            group.MapGet("/paged", async ([AsParameters] GetChequesVariosPaginatedQuery query, ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetChequesVariosPaged")
            .RequireAuthorization("CHEQUESVARIOS.VIEW");

            group.MapGet("/{code}", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new GetChequeVarioByCodeQuery(code));
                return Results.Ok(result);
            })
            .WithName("GetChequeVarioByCode")
            .RequireAuthorization("CHEQUESVARIOS.VIEW");

            group.MapPut("/{code}", async (string code, UpdateChequeVarioCommand command, ISender sender) =>
            {
                if (!string.Equals(code, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.UPDATE");

            // Reemplaza las líneas del cheque.
            group.MapPut("/{code}/lineas", async (string code, SetChequeVarioLineasCommand command, ISender sender) =>
            {
                if (!string.Equals(code, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("SetChequeVarioLineas")
            .RequireAuthorization("CHEQUESVARIOS.UPDATE");

            group.MapPost("/{code}/asiento", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new GenerarAsientoChequeVarioCommand(code));
                return Results.Ok(result);
            })
            .WithName("GenerarAsientoChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.UPDATE");

            group.MapPost("/{code}/anulacion", async (string code, AnularChequeVarioBody body, ISender sender) =>
            {
                var result = await sender.Send(new AnularChequeVarioCommand(
                    code, body.AnularOperacion, body.AnularAsiento, body.LiberarCheque));
                return Results.Ok(result);
            })
            .WithName("AnularChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.UPDATE");

            // Detracciones de adquiriente sin cheque (legacy COM_SP_BUS_DETRACCION_COM).
            group.MapGet("/detracciones-disponibles", async (string? year, string? period, string? lotNumber, ISender sender) =>
            {
                var result = await sender.Send(new GetDetraccionesDisponiblesChequeVarioQuery(year, period, lotNumber));
                return Results.Ok(result);
            })
            .WithName("GetDetraccionesDisponiblesChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.VIEW");

            group.MapPost("/{code}/detracciones", async (string code, AnexarDetraccionesBody body, ISender sender) =>
            {
                var result = await sender.Send(new AnexarDetraccionesChequeVarioCommand(code, body.Lotes));
                return Results.Ok(result);
            })
            .WithName("AnexarDetraccionesChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.UPDATE");

            group.MapDelete("/{code}/detracciones", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new DesanexarDetraccionesChequeVarioCommand(code));
                return Results.Ok(result);
            })
            .WithName("DesanexarDetraccionesChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.UPDATE");

            group.MapPost("/{code}/impresion", async (string code, ISender sender) =>
            {
                var result = await sender.Send(new MarcarImpresionChequeVarioCommand(code));
                return Results.Ok(result);
            })
            .WithName("MarcarImpresionChequeVario")
            .RequireAuthorization("CHEQUESVARIOS.UPDATE");
        }
    }

    public record AnexarDetraccionesBody(List<DetraccionLoteKey> Lotes);

    public record AnularChequeVarioBody(bool AnularOperacion, bool AnularAsiento, bool LiberarCheque);
}
