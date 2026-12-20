using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.CreateSubAreaHoraAl40;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.ExportSubAreasHorasAl40;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.GetSubAreaHoraAl40ById;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.GetSubAreasHorasAl40Paginated;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.ToggleSubAreaHoraAl40Status;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.UpdateSubAreaHoraAl40;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class SubAreasHorasAl40Endpoints
    {
        public static void MapSubAreasHorasAl40Endpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/horas-al-40-subareas")
                .WithTags("SubAreasHorasAl40 (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateSubAreaHoraAl40Command command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/horas-al-40-subareas/{result.Id}", result);
            })
            .WithName("CreateSubAreaHoraAl40")
            .RequireAuthorization("HORAS40SUBAREA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetSubAreasHorasAl40PaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSubAreasHorasAl40PagedQueryString")
            .RequireAuthorization("HORAS40SUBAREA.VIEW");

            group.MapPost("/paged/body", async (
                GetSubAreasHorasAl40PaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSubAreasHorasAl40PagedBody")
            .RequireAuthorization("HORAS40SUBAREA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportSubAreasHorasAl40Query query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSubAreasHorasAl40Excel")
            .RequireAuthorization("HORAS40SUBAREA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportSubAreasHorasAl40Query query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSubAreasHorasAl40Pdf")
            .RequireAuthorization("HORAS40SUBAREA.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetSubAreaHoraAl40ByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetSubAreaHoraAl40ById")
            .RequireAuthorization("HORAS40SUBAREA.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateSubAreaHoraAl40Command command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateSubAreaHoraAl40")
            .RequireAuthorization("HORAS40SUBAREA.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleSubAreaHoraAl40StatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleSubAreaHoraAl40Status")
            .RequireAuthorization("HORAS40SUBAREA.UPDATE");
        }
    }
}
