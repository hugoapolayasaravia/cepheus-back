using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.CreateConcepto;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.ExportConceptos;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.GetConceptoByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.GetConceptosPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.ToggleConceptoStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.UpdateConcepto;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class ConceptosEndpoints
    {
        public static void MapConceptosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/conceptos")
                .WithTags("Conceptos (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateConceptoCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/conceptos/{result.Code}", result);
            })
            .WithName("CreateConcepto")
            .RequireAuthorization("CONCEPTOS.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetConceptosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetConceptosPagedQueryString")
            .RequireAuthorization("CONCEPTOS.VIEW");

            group.MapPost("/paged/body", async (
                GetConceptosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetConceptosPagedBody")
            .RequireAuthorization("CONCEPTOS.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportConceptosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportConceptosExcel")
            .RequireAuthorization("CONCEPTOS.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportConceptosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportConceptosPdf")
            .RequireAuthorization("CONCEPTOS.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetConceptoByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetConceptoByCode")
            .RequireAuthorization("CONCEPTOS.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateConceptoCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateConcepto")
            .RequireAuthorization("CONCEPTOS.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleConceptoStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleConceptoStatus")
            .RequireAuthorization("CONCEPTOS.UPDATE");
        }
    }
}
