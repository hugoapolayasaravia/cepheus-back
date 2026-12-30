using Cepheus.Application.Features.Rrhh.Transacciones.ConceptosCalculo;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Transacciones
{
    public static class ConceptosCalculoEndpoints
    {
        public static void MapConceptosCalculoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/transacciones/conceptos-calculo")
                .WithTags("Conceptos a calcular (RRHH)")
                .RequireAuthorization();

            group.MapGet("/listado", async ([AsParameters] ListadoConceptosCalculoQuery query, ISender sender) =>
                    Results.Ok(await sender.Send(query)))
                .WithName("ListadoConceptosCalculo")
                .RequireAuthorization("CONCEPTOSCALCULO.VIEW");

            group.MapGet("/personas", async ([AsParameters] PersonasConceptoQuery query, ISender sender) =>
                    Results.Ok(await sender.Send(query)))
                .WithName("PersonasConceptoCalculo")
                .RequireAuthorization("CONCEPTOSCALCULO.VIEW");

            group.MapGet("/formulas", async ([AsParameters] FormulasTipoQuery query, ISender sender) =>
                    Results.Ok(await sender.Send(query)))
                .WithName("FormulasTipoCalculo")
                .RequireAuthorization("CONCEPTOSCALCULO.VIEW");

            group.MapPost("/", async (SaveConceptoCalculoCommand command, ISender sender) =>
                {
                    await sender.Send(command with { Id = null });
                    return Results.NoContent();
                })
                .WithName("CreateConceptoCalculo")
                .RequireAuthorization("CONCEPTOSCALCULO.CREATE");

            group.MapPut("/", async (SaveConceptoCalculoCommand command, ISender sender) =>
                {
                    if (command.Id is null) return Results.BadRequest();
                    await sender.Send(command);
                    return Results.NoContent();
                })
                .WithName("UpdateConceptoCalculo")
                .RequireAuthorization("CONCEPTOSCALCULO.UPDATE");

            group.MapDelete("/{id:int}", async (int id, ISender sender) =>
                {
                    await sender.Send(new DeleteConceptoCalculoCommand(id));
                    return Results.NoContent();
                })
                .WithName("DeleteConceptoCalculo")
                .RequireAuthorization("CONCEPTOSCALCULO.UPDATE");
        }
    }
}
