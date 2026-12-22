using Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.CopiarHorariosSemana;
using Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.ListadoHorariosSemana;
using Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.SaveHorariosSemanaLote;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class HorariosSemanaEndpoints
    {
        public static void MapHorariosSemanaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/horarios-semana")
                .WithTags("Horarios por semana (RRHH)")
                .RequireAuthorization();

            group.MapGet("/listado", async ([AsParameters] ListadoHorariosSemanaQuery query, ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("ListadoHorariosSemana")
            .RequireAuthorization("HORARIOSSEMANA.VIEW");

            group.MapPut("/lote", async (SaveHorariosSemanaLoteCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("SaveHorariosSemanaLote")
            .RequireAuthorization("HORARIOSSEMANA.UPDATE");

            group.MapPost("/copiar", async (CopiarHorariosSemanaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("CopiarHorariosSemana")
            .RequireAuthorization("HORARIOSSEMANA.UPDATE");
        }
    }
}
