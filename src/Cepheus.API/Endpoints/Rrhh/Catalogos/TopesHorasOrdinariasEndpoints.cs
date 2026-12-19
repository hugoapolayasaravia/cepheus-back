using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.CreateTopeHorasOrdinarias;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.ExportTopesHorasOrdinarias;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.GetTopeHorasOrdinariasByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.GetTopesHorasOrdinariasPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.ToggleTopeHorasOrdinariasStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.UpdateTopeHorasOrdinarias;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class TopesHorasOrdinariasEndpoints
    {
        public static void MapTopesHorasOrdinariasEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/topes-horas-ordinarias")
                .WithTags("TopesHorasOrdinarias (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateTopeHorasOrdinariasCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/topes-horas-ordinarias/{result.Code}", result);
            })
            .WithName("CreateTopeHorasOrdinarias")
            .RequireAuthorization("TOPESHORASORD.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetTopesHorasOrdinariasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetTopesHorasOrdinariasPagedQueryString")
            .RequireAuthorization("TOPESHORASORD.VIEW");

            group.MapPost("/paged/body", async (
                GetTopesHorasOrdinariasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetTopesHorasOrdinariasPagedBody")
            .RequireAuthorization("TOPESHORASORD.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportTopesHorasOrdinariasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportTopesHorasOrdinariasExcel")
            .RequireAuthorization("TOPESHORASORD.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportTopesHorasOrdinariasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportTopesHorasOrdinariasPdf")
            .RequireAuthorization("TOPESHORASORD.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetTopeHorasOrdinariasByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetTopeHorasOrdinariasByCode")
            .RequireAuthorization("TOPESHORASORD.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateTopeHorasOrdinariasCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateTopeHorasOrdinarias")
            .RequireAuthorization("TOPESHORASORD.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleTopeHorasOrdinariasStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleTopeHorasOrdinariasStatus")
            .RequireAuthorization("TOPESHORASORD.UPDATE");
        }
    }
}
