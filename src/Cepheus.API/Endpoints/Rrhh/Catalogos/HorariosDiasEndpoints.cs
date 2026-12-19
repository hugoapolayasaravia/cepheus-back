using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.CreateHorarioDia;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.ExportHorariosDias;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.GetHorarioDiaById;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.GetHorariosDiasPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.ToggleHorarioDiaStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.UpdateHorarioDia;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class HorariosDiasEndpoints
    {
        public static void MapHorariosDiasEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/horarios-dias")
                .WithTags("HorariosDias (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateHorarioDiaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/horarios-dias/{result.Id}", result);
            })
            .WithName("CreateHorarioDia")
            .RequireAuthorization("HORARIOSDIAS.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetHorariosDiasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetHorariosDiasPagedQueryString")
            .RequireAuthorization("HORARIOSDIAS.VIEW");

            group.MapPost("/paged/body", async (
                GetHorariosDiasPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetHorariosDiasPagedBody")
            .RequireAuthorization("HORARIOSDIAS.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportHorariosDiasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportHorariosDiasExcel")
            .RequireAuthorization("HORARIOSDIAS.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportHorariosDiasQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportHorariosDiasPdf")
            .RequireAuthorization("HORARIOSDIAS.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetHorarioDiaByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetHorarioDiaById")
            .RequireAuthorization("HORARIOSDIAS.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateHorarioDiaCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateHorarioDia")
            .RequireAuthorization("HORARIOSDIAS.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleHorarioDiaStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleHorarioDiaStatus")
            .RequireAuthorization("HORARIOSDIAS.UPDATE");
        }
    }
}
