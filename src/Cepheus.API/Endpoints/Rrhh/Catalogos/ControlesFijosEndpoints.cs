using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.CreateControlFijo;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.ExportControlesFijos;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.GetControlFijoByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.GetControlesFijosPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.ToggleControlFijoStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.UpdateControlFijo;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class ControlesFijosEndpoints
    {
        public static void MapControlesFijosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/controles-fijos")
                .WithTags("ControlesFijos (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateControlFijoCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/controles-fijos/{result.Code}", result);
            })
            .WithName("CreateControlFijo")
            .RequireAuthorization("CONTROLESFIJOS.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetControlesFijosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetControlesFijosPagedQueryString")
            .RequireAuthorization("CONTROLESFIJOS.VIEW");

            group.MapPost("/paged/body", async (
                GetControlesFijosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetControlesFijosPagedBody")
            .RequireAuthorization("CONTROLESFIJOS.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportControlesFijosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportControlesFijosExcel")
            .RequireAuthorization("CONTROLESFIJOS.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportControlesFijosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportControlesFijosPdf")
            .RequireAuthorization("CONTROLESFIJOS.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetControlFijoByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetControlFijoByCode")
            .RequireAuthorization("CONTROLESFIJOS.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateControlFijoCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateControlFijo")
            .RequireAuthorization("CONTROLESFIJOS.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleControlFijoStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleControlFijoStatus")
            .RequireAuthorization("CONTROLESFIJOS.UPDATE");
        }
    }
}
