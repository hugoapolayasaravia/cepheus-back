using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.CreateAfpTasa;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.ExportAfpTasas;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.GetAfpTasaById;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.GetAfpTasasPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.ToggleAfpTasaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.UpdateAfpTasa;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class AfpTasasEndpoints
    {
        public static void MapAfpTasasEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/tasas-afp")
                .WithTags("AfpTasas (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateAfpTasaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/tasas-afp/{result.Id}", result);
            })
            .WithName("CreateAfpTasa")
            .RequireAuthorization("TASASAFP.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetAfpTasasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetAfpTasasPagedQueryString")
            .RequireAuthorization("TASASAFP.VIEW");

            group.MapPost("/paged/body", async (
                GetAfpTasasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetAfpTasasPagedBody")
            .RequireAuthorization("TASASAFP.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportAfpTasasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportAfpTasasExcel")
            .RequireAuthorization("TASASAFP.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportAfpTasasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportAfpTasasPdf")
            .RequireAuthorization("TASASAFP.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetAfpTasaByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetAfpTasaById")
            .RequireAuthorization("TASASAFP.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateAfpTasaCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("El identificador de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateAfpTasa")
            .RequireAuthorization("TASASAFP.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleAfpTasaStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleAfpTasaStatus")
            .RequireAuthorization("TASASAFP.UPDATE");
        }
    }
}
