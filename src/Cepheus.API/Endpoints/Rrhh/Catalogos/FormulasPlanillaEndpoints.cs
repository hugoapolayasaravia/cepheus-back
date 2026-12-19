using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.CreateFormulaPlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.ExportFormulasPlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.GetFormulaPlanillaByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.GetFormulasPlanillaPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.ToggleFormulaPlanillaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.UpdateFormulaPlanilla;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class FormulasPlanillaEndpoints
    {
        public static void MapFormulasPlanillaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/formulas-planilla")
                .WithTags("FormulasPlanilla (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateFormulaPlanillaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/formulas-planilla/{result.Code}", result);
            })
            .WithName("CreateFormulaPlanilla")
            .RequireAuthorization("FORMULASPLANILLA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetFormulasPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetFormulasPlanillaPagedQueryString")
            .RequireAuthorization("FORMULASPLANILLA.VIEW");

            group.MapPost("/paged/body", async (
                GetFormulasPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetFormulasPlanillaPagedBody")
            .RequireAuthorization("FORMULASPLANILLA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportFormulasPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportFormulasPlanillaExcel")
            .RequireAuthorization("FORMULASPLANILLA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportFormulasPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportFormulasPlanillaPdf")
            .RequireAuthorization("FORMULASPLANILLA.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetFormulaPlanillaByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetFormulaPlanillaByCode")
            .RequireAuthorization("FORMULASPLANILLA.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateFormulaPlanillaCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateFormulaPlanilla")
            .RequireAuthorization("FORMULASPLANILLA.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleFormulaPlanillaStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleFormulaPlanillaStatus")
            .RequireAuthorization("FORMULASPLANILLA.UPDATE");
        }
    }
}
