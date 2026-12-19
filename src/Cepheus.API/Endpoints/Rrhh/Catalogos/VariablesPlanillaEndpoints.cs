using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.CreateVariablePlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.ExportVariablesPlanilla;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.GetVariablePlanillaByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.GetVariablesPlanillaPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.ToggleVariablePlanillaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.UpdateVariablePlanilla;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class VariablesPlanillaEndpoints
    {
        public static void MapVariablesPlanillaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/variables-planilla")
                .WithTags("VariablesPlanilla (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateVariablePlanillaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/variables-planilla/{result.Code}", result);
            })
            .WithName("CreateVariablePlanilla")
            .RequireAuthorization("VARIABLESPLANILLA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetVariablesPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetVariablesPlanillaPagedQueryString")
            .RequireAuthorization("VARIABLESPLANILLA.VIEW");

            group.MapPost("/paged/body", async (
                GetVariablesPlanillaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetVariablesPlanillaPagedBody")
            .RequireAuthorization("VARIABLESPLANILLA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportVariablesPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportVariablesPlanillaExcel")
            .RequireAuthorization("VARIABLESPLANILLA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportVariablesPlanillaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportVariablesPlanillaPdf")
            .RequireAuthorization("VARIABLESPLANILLA.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetVariablePlanillaByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetVariablePlanillaByCode")
            .RequireAuthorization("VARIABLESPLANILLA.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateVariablePlanillaCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateVariablePlanilla")
            .RequireAuthorization("VARIABLESPLANILLA.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleVariablePlanillaStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleVariablePlanillaStatus")
            .RequireAuthorization("VARIABLESPLANILLA.UPDATE");
        }
    }
}
