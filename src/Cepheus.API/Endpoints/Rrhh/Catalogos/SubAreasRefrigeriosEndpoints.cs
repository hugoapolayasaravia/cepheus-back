using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.CreateSubAreaRefrigerio;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.ExportSubAreasRefrigerios;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.GetSubAreaRefrigerioById;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.GetSubAreasRefrigeriosPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.ToggleSubAreaRefrigerioStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.UpdateSubAreaRefrigerio;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class SubAreasRefrigeriosEndpoints
    {
        public static void MapSubAreasRefrigeriosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/refrigerios-subareas")
                .WithTags("SubAreasRefrigerios (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateSubAreaRefrigerioCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/refrigerios-subareas/{result.Id}", result);
            })
            .WithName("CreateSubAreaRefrigerio")
            .RequireAuthorization("REFRIGERIOSSUBAREA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetSubAreasRefrigeriosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSubAreasRefrigeriosPagedQueryString")
            .RequireAuthorization("REFRIGERIOSSUBAREA.VIEW");

            group.MapPost("/paged/body", async (
                GetSubAreasRefrigeriosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSubAreasRefrigeriosPagedBody")
            .RequireAuthorization("REFRIGERIOSSUBAREA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportSubAreasRefrigeriosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSubAreasRefrigeriosExcel")
            .RequireAuthorization("REFRIGERIOSSUBAREA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportSubAreasRefrigeriosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSubAreasRefrigeriosPdf")
            .RequireAuthorization("REFRIGERIOSSUBAREA.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetSubAreaRefrigerioByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetSubAreaRefrigerioById")
            .RequireAuthorization("REFRIGERIOSSUBAREA.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateSubAreaRefrigerioCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateSubAreaRefrigerio")
            .RequireAuthorization("REFRIGERIOSSUBAREA.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleSubAreaRefrigerioStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleSubAreaRefrigerioStatus")
            .RequireAuthorization("REFRIGERIOSSUBAREA.UPDATE");
        }
    }
}
