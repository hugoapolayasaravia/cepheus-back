using Cepheus.Application.Features.Rrhh.Transacciones.Novedades;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetPeriodos;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class NovedadesEndpoints
    {
        public static void MapNovedadesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/novedades")
                .WithTags("Novedades de la semana (RRHH)")
                .RequireAuthorization();

            group.MapGet("/listado", async ([AsParameters] ListadoNovedadesQuery query, ISender sender) =>
                    Results.Ok(await sender.Send(query)))
                .WithName("ListadoNovedades")
                .RequireAuthorization("NOVEDADESSEMANA.VIEW");

            // Semanas o meses según el tipo de trabajador (mismo criterio que la planilla).
            group.MapGet("/periodos", async (int year, string? tipoTrabajadorCode, ISender sender) =>
                    Results.Ok(await sender.Send(new GetPeriodosQuery(year, tipoTrabajadorCode))))
                .WithName("GetPeriodosNovedad")
                .RequireAuthorization("NOVEDADESSEMANA.VIEW");

            group.MapGet("/codigos", async (ISender sender) => Results.Ok(await sender.Send(new CodigosNovedadQuery())))
                .WithName("CodigosNovedad")
                .RequireAuthorization("NOVEDADESSEMANA.VIEW");

            group.MapPost("/", async (SaveNovedadCommand command, ISender sender) =>
                {
                    await sender.Send(command with { Id = null });
                    return Results.NoContent();
                })
                .WithName("CreateNovedad")
                .RequireAuthorization("NOVEDADESSEMANA.CREATE");

            group.MapPut("/", async (SaveNovedadCommand command, ISender sender) =>
                {
                    if (command.Id is null) return Results.BadRequest();
                    await sender.Send(command);
                    return Results.NoContent();
                })
                .WithName("UpdateNovedad")
                .RequireAuthorization("NOVEDADESSEMANA.UPDATE");

            group.MapDelete("/{id:int}", async (int id, ISender sender) =>
                {
                    await sender.Send(new DeleteNovedadCommand(id));
                    return Results.NoContent();
                })
                .WithName("DeleteNovedad")
                .RequireAuthorization("NOVEDADESSEMANA.UPDATE");
        }
    }
}
