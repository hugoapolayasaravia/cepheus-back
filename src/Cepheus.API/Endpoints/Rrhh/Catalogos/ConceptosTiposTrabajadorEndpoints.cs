using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.CreateConceptoTipoTrabajador;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.ExportConceptosTiposTrabajador;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.GetConceptoTipoTrabajadorById;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.GetConceptosTiposTrabajadorPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.ToggleConceptoTipoTrabajadorStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.UpdateConceptoTipoTrabajador;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class ConceptosTiposTrabajadorEndpoints
    {
        public static void MapConceptosTiposTrabajadorEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/conceptos-tipos-trabajador")
                .WithTags("ConceptosTiposTrabajador (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateConceptoTipoTrabajadorCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/conceptos-tipos-trabajador/{result.Id}", result);
            })
            .WithName("CreateConceptoTipoTrabajador")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetConceptosTiposTrabajadorPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetConceptosTiposTrabajadorPagedQueryString")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.VIEW");

            group.MapPost("/paged/body", async (
                GetConceptosTiposTrabajadorPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetConceptosTiposTrabajadorPagedBody")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportConceptosTiposTrabajadorQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportConceptosTiposTrabajadorExcel")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportConceptosTiposTrabajadorQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportConceptosTiposTrabajadorPdf")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetConceptoTipoTrabajadorByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetConceptoTipoTrabajadorById")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateConceptoTipoTrabajadorCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateConceptoTipoTrabajador")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleConceptoTipoTrabajadorStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleConceptoTipoTrabajadorStatus")
            .RequireAuthorization("CONCEPTOSTIPOTRAB.UPDATE");
        }
    }
}
