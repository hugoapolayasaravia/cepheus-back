using Cepheus.Application.Features.Rrhh.Transacciones.Gratificaciones;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class GratificacionesEndpoints
    {
        public static void MapGratificacionesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/gratificaciones")
                .WithTags("Gratificaciones (RRHH)")
                .RequireAuthorization();

            group.MapGet("/listado", async ([AsParameters] ListadoGratificacionQuery query, ISender sender) =>
                Results.Ok(await sender.Send(query)))
            .WithName("ListadoGratificaciones")
            .RequireAuthorization("GRATIFICACIONES.VIEW");

            group.MapPost("/procesar", async (ProcesarGratificacionCommand command, ISender sender) =>
                Results.Ok(await sender.Send(command)))
            .WithName("ProcesarGratificacion")
            .RequireAuthorization("GRATIFICACIONES.UPDATE");
        }
    }
}
