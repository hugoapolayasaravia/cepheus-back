using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.CreateHorarioSubArea;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.ExportHorariosSubAreas;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.GetHorarioSubAreaById;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.GetHorariosSubAreasPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.ToggleHorarioSubAreaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.UpdateHorarioSubArea;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class HorariosSubAreasEndpoints
    {
        public static void MapHorariosSubAreasEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/horarios-subareas")
                .WithTags("HorariosSubAreas (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateHorarioSubAreaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/horarios-subareas/{result.Id}", result);
            })
            .WithName("CreateHorarioSubArea")
            .RequireAuthorization("HORARIOSSUBAREA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetHorariosSubAreasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetHorariosSubAreasPagedQueryString")
            .RequireAuthorization("HORARIOSSUBAREA.VIEW");

            group.MapPost("/paged/body", async (
                GetHorariosSubAreasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetHorariosSubAreasPagedBody")
            .RequireAuthorization("HORARIOSSUBAREA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportHorariosSubAreasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportHorariosSubAreasExcel")
            .RequireAuthorization("HORARIOSSUBAREA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportHorariosSubAreasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportHorariosSubAreasPdf")
            .RequireAuthorization("HORARIOSSUBAREA.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetHorarioSubAreaByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetHorarioSubAreaById")
            .RequireAuthorization("HORARIOSSUBAREA.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateHorarioSubAreaCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateHorarioSubArea")
            .RequireAuthorization("HORARIOSSUBAREA.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleHorarioSubAreaStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleHorarioSubAreaStatus")
            .RequireAuthorization("HORARIOSSUBAREA.UPDATE");
        }
    }
}
