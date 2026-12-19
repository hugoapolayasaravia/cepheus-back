using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.CreateFeriado;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.ExportFeriados;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.GetFeriadoById;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.GetFeriadosPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.ToggleFeriadoStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.UpdateFeriado;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class FeriadosEndpoints
    {
        public static void MapFeriadosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/feriados")
                .WithTags("Feriados (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateFeriadoCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/feriados/{result.Id}", result);
            })
            .WithName("CreateFeriado")
            .RequireAuthorization("FERIADOS.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetFeriadosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetFeriadosPagedQueryString")
            .RequireAuthorization("FERIADOS.VIEW");

            group.MapPost("/paged/body", async (
                GetFeriadosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetFeriadosPagedBody")
            .RequireAuthorization("FERIADOS.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportFeriadosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportFeriadosExcel")
            .RequireAuthorization("FERIADOS.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportFeriadosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportFeriadosPdf")
            .RequireAuthorization("FERIADOS.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetFeriadoByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetFeriadoById")
            .RequireAuthorization("FERIADOS.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateFeriadoCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateFeriado")
            .RequireAuthorization("FERIADOS.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleFeriadoStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleFeriadoStatus")
            .RequireAuthorization("FERIADOS.UPDATE");
        }
    }
}
