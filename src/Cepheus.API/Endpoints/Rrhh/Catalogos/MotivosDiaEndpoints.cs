using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.CreateMotivoDia;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.ExportMotivosDia;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.GetMotivoDiaByCode;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.GetMotivosDiaPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.ToggleMotivoDiaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.UpdateMotivoDia;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class MotivosDiaEndpoints
    {
        public static void MapMotivosDiaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/motivos-dia")
                .WithTags("MotivosDia (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateMotivoDiaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/motivos-dia/{result.Code}", result);
            })
            .WithName("CreateMotivoDia")
            .RequireAuthorization("MOTIVOSDIA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetMotivosDiaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetMotivosDiaPagedQueryString")
            .RequireAuthorization("MOTIVOSDIA.VIEW");

            group.MapPost("/paged/body", async (
                GetMotivosDiaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetMotivosDiaPagedBody")
            .RequireAuthorization("MOTIVOSDIA.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportMotivosDiaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportMotivosDiaExcel")
            .RequireAuthorization("MOTIVOSDIA.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportMotivosDiaQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportMotivosDiaPdf")
            .RequireAuthorization("MOTIVOSDIA.EXPORT_PDF");

            group.MapGet("/{codigo}", async (string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetMotivoDiaByCodeQuery(codigo));
                return Results.Ok(result);
            })
            .WithName("GetMotivoDiaByCode")
            .RequireAuthorization("MOTIVOSDIA.VIEW");

            group.MapPut("/{codigo}", async (string codigo, UpdateMotivoDiaCommand command, ISender sender) =>
            {
                if (!string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("El código de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateMotivoDia")
            .RequireAuthorization("MOTIVOSDIA.UPDATE");

            group.MapPatch("/{codigo}/toggle-status", async (string codigo, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleMotivoDiaStatusCommand(codigo));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleMotivoDiaStatus")
            .RequireAuthorization("MOTIVOSDIA.UPDATE");
        }
    }
}
