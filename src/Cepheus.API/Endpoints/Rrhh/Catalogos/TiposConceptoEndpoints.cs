using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.CreateTipoConcepto;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.ExportTiposConcepto;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.GetTipoConceptoByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.GetTiposConceptoPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.ToggleTipoConceptoStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.UpdateTipoConcepto;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class TiposConceptoEndpoints
    {
        public static void MapTiposConceptoEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/tipos-concepto")
                .WithTags("TiposConcepto (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateTipoConceptoCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/tipos-concepto/{result.Code}", result);
            })
            .WithName("CreateTipoConcepto")
            .RequireAuthorization("TIPOSCONCEPTO.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetTiposConceptoPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetTiposConceptoPagedQueryString")
            .RequireAuthorization("TIPOSCONCEPTO.VIEW");

            group.MapPost("/paged/body", async (
                GetTiposConceptoPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetTiposConceptoPagedBody")
            .RequireAuthorization("TIPOSCONCEPTO.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportTiposConceptoQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportTiposConceptoExcel")
            .RequireAuthorization("TIPOSCONCEPTO.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportTiposConceptoQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportTiposConceptoPdf")
            .RequireAuthorization("TIPOSCONCEPTO.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetTipoConceptoByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetTipoConceptoByCode")
            .RequireAuthorization("TIPOSCONCEPTO.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateTipoConceptoCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateTipoConcepto")
            .RequireAuthorization("TIPOSCONCEPTO.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleTipoConceptoStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleTipoConceptoStatus")
            .RequireAuthorization("TIPOSCONCEPTO.UPDATE");
        }
    }
}
