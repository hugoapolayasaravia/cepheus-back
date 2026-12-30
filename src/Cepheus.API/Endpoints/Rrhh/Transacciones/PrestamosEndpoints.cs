using Cepheus.Application.Features.Rrhh.Transacciones.Prestamos;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class PrestamosEndpoints
    {
        public static void MapPrestamosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/prestamos")
                .WithTags("Préstamos al personal (RRHH)")
                .RequireAuthorization();

            group.MapGet("/listado", async ([AsParameters] ListadoPrestamosQuery query, ISender sender) =>
                    Results.Ok(await sender.Send(query)))
                .WithName("ListadoPrestamos")
                .RequireAuthorization("PRESTAMOSPERSONAL.VIEW");

            group.MapGet("/{id:int}", async (int id, ISender sender) => Results.Ok(await sender.Send(new GetPrestamoQuery(id))))
                .WithName("GetPrestamo")
                .RequireAuthorization("PRESTAMOSPERSONAL.VIEW");

            group.MapGet("/programar", async ([AsParameters] ProgramarCuotasQuery query, ISender sender) =>
                    Results.Ok(await sender.Send(query)))
                .WithName("ProgramarCuotas")
                .RequireAuthorization("PRESTAMOSPERSONAL.VIEW");

            group.MapPost("/", async (SavePrestamoCommand command, ISender sender) =>
                    Results.Ok(await sender.Send(command with { Id = null })))
                .WithName("CreatePrestamo")
                .RequireAuthorization("PRESTAMOSPERSONAL.CREATE");

            group.MapPut("/", async (SavePrestamoCommand command, ISender sender) =>
                {
                    if (command.Id is null) return Results.BadRequest();
                    return Results.Ok(await sender.Send(command));
                })
                .WithName("UpdatePrestamo")
                .RequireAuthorization("PRESTAMOSPERSONAL.UPDATE");

            group.MapDelete("/{id:int}", async (int id, ISender sender) =>
                {
                    await sender.Send(new DeletePrestamoCommand(id));
                    return Results.NoContent();
                })
                .WithName("DeletePrestamo")
                .RequireAuthorization("PRESTAMOSPERSONAL.UPDATE");
        }
    }
}
