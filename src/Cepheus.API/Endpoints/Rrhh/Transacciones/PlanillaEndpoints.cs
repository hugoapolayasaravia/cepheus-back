using Cepheus.Application.Features.Rrhh.Transacciones.AsientoPlanilla;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.CerrarPlanilla;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetBoletas;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetPeriodos;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.GetPlanillaTrabajador;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ListadoPlanilla;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ProcesarPlanilla;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class PlanillaEndpoints
    {
        public static void MapPlanillaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/planilla")
                .WithTags("Planilla semanal (RRHH)")
                .RequireAuthorization();

            // Semanas o meses según el tipo de trabajador.
            group.MapGet("/periodos", async (int year, string? tipoTrabajadorCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetPeriodosQuery(year, tipoTrabajadorCode))))
            .WithName("GetPeriodosPlanilla")
            .RequireAuthorization("PLANILLASEMANAL.VIEW");

            group.MapGet("/listado", async ([AsParameters] ListadoPlanillaQuery query, ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("ListadoPlanilla")
            .RequireAuthorization("PLANILLASEMANAL.VIEW");

            group.MapGet("/{year:int}/{weekCode}/{trabajadorCode}", async (
                int year, string weekCode, string trabajadorCode, ISender sender) =>
            {
                var result = await sender.Send(new GetPlanillaTrabajadorQuery(year, weekCode, trabajadorCode));
                return Results.Ok(result);
            })
            .WithName("GetPlanillaTrabajador")
            .RequireAuthorization("PLANILLASEMANAL.VIEW");

            group.MapGet("/boletas", async ([AsParameters] GetBoletasQuery query, ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetBoletas")
            .RequireAuthorization("PLANILLASEMANAL.VIEW");

            group.MapPost("/procesar", async (ProcesarPlanillaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("ProcesarPlanilla")
            .RequireAuthorization("PLANILLASEMANAL.UPDATE");

            group.MapPost("/cierre", async (CerrarPlanillaCommand command, ISender sender) =>
            {
                await sender.Send(command);
                return Results.NoContent();
            })
            .WithName("CerrarPlanilla")
            .RequireAuthorization("PLANILLASEMANAL.UPDATE");

            // Asiento contable de la semana (plantilla del proceso PlanillaSemanal).
            group.MapGet("/asiento", async (int year, string weekCode, string tipoTrabajadorCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetAsientoPlanillaQuery(year, weekCode, tipoTrabajadorCode))))
            .WithName("GetAsientoPlanilla")
            .RequireAuthorization("PLANILLASEMANAL.VIEW");

            group.MapPost("/asiento", async (GenerarAsientoPlanillaCommand command, ISender sender) =>
                Results.Ok(await sender.Send(command)))
            .WithName("GenerarAsientoPlanilla")
            .RequireAuthorization("PLANILLASEMANAL.UPDATE");

            group.MapPost("/asiento/anular", async (AnularAsientoPlanillaCommand command, ISender sender) =>
            {
                await sender.Send(command);
                return Results.NoContent();
            })
            .WithName("AnularAsientoPlanilla")
            .RequireAuthorization("PLANILLASEMANAL.UPDATE");
        }
    }
}
