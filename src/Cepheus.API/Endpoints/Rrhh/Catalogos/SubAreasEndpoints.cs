using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.CreateSubArea;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.ExportSubAreas;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.GetSubAreaByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.GetSubAreasPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.ToggleSubAreaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.UpdateSubArea;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class SubAreasEndpoints
    {
        public static void MapSubAreasEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/subareas")
                .WithTags("SubAreas (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateSubAreaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/subareas/{result.Code}", result);
            })
            .WithName("CreateSubArea")
            .RequireAuthorization("SUBAREAS.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetSubAreasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSubAreasPagedQueryString")
            .RequireAuthorization("SUBAREAS.VIEW");

            group.MapPost("/paged/body", async (
                GetSubAreasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSubAreasPagedBody")
            .RequireAuthorization("SUBAREAS.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportSubAreasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSubAreasExcel")
            .RequireAuthorization("SUBAREAS.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportSubAreasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSubAreasPdf")
            .RequireAuthorization("SUBAREAS.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetSubAreaByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetSubAreaByCode")
            .RequireAuthorization("SUBAREAS.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateSubAreaCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateSubArea")
            .RequireAuthorization("SUBAREAS.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleSubAreaStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleSubAreaStatus")
            .RequireAuthorization("SUBAREAS.UPDATE");
        }
    }
}
