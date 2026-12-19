using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.CreateTipoPlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.ExportTiposPlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.GetTipoPlanillaByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.GetTiposPlanillaPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.ToggleTipoPlanillaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.UpdateTipoPlanilla;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class TiposPlanillaEndpoints
    {
        public static void MapTiposPlanillaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/tipos-planilla")
                .WithTags("TiposPlanilla (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateTipoPlanillaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/tipos-planilla/{result.Code}", result);
            })
            .WithName("CreateTipoPlanilla")
            .RequireAuthorization("TIPOSPLANILLA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetTiposPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetTiposPlanillaPagedQueryString")
            .RequireAuthorization("TIPOSPLANILLA.VIEW");

            group.MapPost("/paged/body", async (
                GetTiposPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetTiposPlanillaPagedBody")
            .RequireAuthorization("TIPOSPLANILLA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportTiposPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportTiposPlanillaExcel")
            .RequireAuthorization("TIPOSPLANILLA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportTiposPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportTiposPlanillaPdf")
            .RequireAuthorization("TIPOSPLANILLA.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetTipoPlanillaByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetTipoPlanillaByCode")
            .RequireAuthorization("TIPOSPLANILLA.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateTipoPlanillaCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateTipoPlanilla")
            .RequireAuthorization("TIPOSPLANILLA.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleTipoPlanillaStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleTipoPlanillaStatus")
            .RequireAuthorization("TIPOSPLANILLA.UPDATE");
        }
    }
}
