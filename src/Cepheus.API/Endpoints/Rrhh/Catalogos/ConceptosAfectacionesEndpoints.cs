using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.CreateConceptoAfectacion;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.ExportConceptosAfectaciones;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.GetConceptoAfectacionById;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.GetConceptosAfectacionesPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.ToggleConceptoAfectacionStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.UpdateConceptoAfectacion;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class ConceptosAfectacionesEndpoints
    {
        public static void MapConceptosAfectacionesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/conceptos-afectaciones")
                .WithTags("ConceptosAfectaciones (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateConceptoAfectacionCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/conceptos-afectaciones/{result.Id}", result);
            })
            .WithName("CreateConceptoAfectacion")
            .RequireAuthorization("CONCEPTOSAFECTA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetConceptosAfectacionesPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetConceptosAfectacionesPagedQueryString")
            .RequireAuthorization("CONCEPTOSAFECTA.VIEW");

            group.MapPost("/paged/body", async (
                GetConceptosAfectacionesPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetConceptosAfectacionesPagedBody")
            .RequireAuthorization("CONCEPTOSAFECTA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportConceptosAfectacionesQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportConceptosAfectacionesExcel")
            .RequireAuthorization("CONCEPTOSAFECTA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportConceptosAfectacionesQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportConceptosAfectacionesPdf")
            .RequireAuthorization("CONCEPTOSAFECTA.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetConceptoAfectacionByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetConceptoAfectacionById")
            .RequireAuthorization("CONCEPTOSAFECTA.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateConceptoAfectacionCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateConceptoAfectacion")
            .RequireAuthorization("CONCEPTOSAFECTA.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleConceptoAfectacionStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleConceptoAfectacionStatus")
            .RequireAuthorization("CONCEPTOSAFECTA.UPDATE");
        }
    }
}
