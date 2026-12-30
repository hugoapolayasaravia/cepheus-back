using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.CalcularTareoSemana;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.GetTareoTrabajador;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.ListadoTareo;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.SaveTareoTrabajador;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class TareoEndpoints
    {
        public static void MapTareoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/tareo")
                .WithTags("Tareo semanal (RRHH)")
                .RequireAuthorization();

            group.MapGet("/listado", async ([AsParameters] ListadoTareoQuery query, ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("ListadoTareo")
            .RequireAuthorization("TAREOSEMANAL.VIEW");

            group.MapGet("/{year:int}/{weekCode}/{trabajadorCode}", async (
                int year, string weekCode, string trabajadorCode, ISender sender) =>
            {
                var result = await sender.Send(new GetTareoTrabajadorQuery(year, weekCode, trabajadorCode));
                return Results.Ok(result);
            })
            .WithName("GetTareoTrabajador")
            .RequireAuthorization("TAREOSEMANAL.VIEW");

            group.MapPut("/trabajador", async (SaveTareoTrabajadorCommand command, ISender sender) =>
            {
                await sender.Send(command);
                return Results.NoContent();
            })
            .WithName("SaveTareoTrabajador")
            .RequireAuthorization("TAREOSEMANAL.UPDATE");

            group.MapPost("/calcular", async (CalcularTareoSemanaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("CalcularTareoSemana")
            .RequireAuthorization("TAREOSEMANAL.UPDATE");
        }
    }
}
