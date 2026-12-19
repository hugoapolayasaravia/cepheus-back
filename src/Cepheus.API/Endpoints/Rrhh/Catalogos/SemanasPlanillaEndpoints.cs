using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.CreateSemanaPlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.ExportSemanasPlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.GetSemanaPlanillaById;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.GetSemanasPlanillaPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.ToggleSemanaPlanillaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.UpdateSemanaPlanilla;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class SemanasPlanillaEndpoints
    {
        public static void MapSemanasPlanillaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/semanas-planilla")
                .WithTags("SemanasPlanilla (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateSemanaPlanillaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/semanas-planilla/{result.Id}", result);
            })
            .WithName("CreateSemanaPlanilla")
            .RequireAuthorization("SEMANASPLANILLA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetSemanasPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSemanasPlanillaPagedQueryString")
            .RequireAuthorization("SEMANASPLANILLA.VIEW");

            group.MapPost("/paged/body", async (
                GetSemanasPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetSemanasPlanillaPagedBody")
            .RequireAuthorization("SEMANASPLANILLA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportSemanasPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSemanasPlanillaExcel")
            .RequireAuthorization("SEMANASPLANILLA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportSemanasPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportSemanasPlanillaPdf")
            .RequireAuthorization("SEMANASPLANILLA.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetSemanaPlanillaByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetSemanaPlanillaById")
            .RequireAuthorization("SEMANASPLANILLA.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateSemanaPlanillaCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateSemanaPlanilla")
            .RequireAuthorization("SEMANASPLANILLA.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleSemanaPlanillaStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleSemanaPlanillaStatus")
            .RequireAuthorization("SEMANASPLANILLA.UPDATE");
        }
    }
}
