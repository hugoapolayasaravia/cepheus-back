using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.CreateControlFijoValor;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.ExportControlesFijosValores;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.GetControlFijoValorById;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.GetControlesFijosValoresPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.ToggleControlFijoValorStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.UpdateControlFijoValor;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class ControlesFijosValoresEndpoints
    {
        public static void MapControlesFijosValoresEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/valores-controles-fijos")
                .WithTags("ControlesFijosValores (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateControlFijoValorCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/valores-controles-fijos/{result.Id}", result);
            })
            .WithName("CreateControlFijoValor")
            .RequireAuthorization("VALORESCONTROLFIJO.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetControlesFijosValoresPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetControlesFijosValoresPagedQueryString")
            .RequireAuthorization("VALORESCONTROLFIJO.VIEW");

            group.MapPost("/paged/body", async (
                GetControlesFijosValoresPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetControlesFijosValoresPagedBody")
            .RequireAuthorization("VALORESCONTROLFIJO.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportControlesFijosValoresQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportControlesFijosValoresExcel")
            .RequireAuthorization("VALORESCONTROLFIJO.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportControlesFijosValoresQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportControlesFijosValoresPdf")
            .RequireAuthorization("VALORESCONTROLFIJO.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetControlFijoValorByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetControlFijoValorById")
            .RequireAuthorization("VALORESCONTROLFIJO.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateControlFijoValorCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("El identificador de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateControlFijoValor")
            .RequireAuthorization("VALORESCONTROLFIJO.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleControlFijoValorStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleControlFijoValorStatus")
            .RequireAuthorization("VALORESCONTROLFIJO.UPDATE");
        }
    }
}
