using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.AnularProgramacionConcreto;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.CerrarProgramacionConcreto;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.CreateProgramacionConcreto;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.ExportProgramacionesConcreto;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.GetLineasDisponiblesProgramacionConcreto;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.GetProgramacionConcretoByCode;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.GetProgramacionesConcretoPaginated;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.UpdateProgramacionConcreto;
using MediatR;

namespace Cepheus.API.Endpoints.Facturacion.Transacciones;

public static class ProgramacionesConcretoEndpoints
{
    private const string Base = "/api/facturacion/transacciones/programaciones-concreto";

    public static void MapProgramacionesConcretoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Base)
            .WithTags("Programaciones de Concreto (Facturación)")
            .RequireAuthorization();

        group.MapPost("/", async (CreateProgramacionConcretoCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Created($"{Base}/{result.Code}", result);
        })
        .WithName("CreateProgramacionConcreto")
        .RequireAuthorization("PROGRAMACIONCONCRETO.CREATE");

        group.MapGet("/paged", async ([AsParameters] GetProgramacionesConcretoPaginatedQuery query, ISender sender) =>
            Results.Ok(await sender.Send(query)))
        .WithName("GetProgramacionesConcretoPaginated")
        .RequireAuthorization("PROGRAMACIONCONCRETO.VIEW");

        group.MapGet("/export/excel", async ([AsParameters] ExportProgramacionesConcretoQuery query, ISender sender) =>
        {
            query.Format = ExportFormat.Excel;
            var file = await sender.Send(query);
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportProgramacionesConcretoExcel")
        .RequireAuthorization("PROGRAMACIONCONCRETO.EXPORT_EXCEL");

        group.MapGet("/export/pdf", async ([AsParameters] ExportProgramacionesConcretoQuery query, ISender sender) =>
        {
            query.Format = ExportFormat.Pdf;
            var file = await sender.Send(query);
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportProgramacionesConcretoPdf")
        .RequireAuthorization("PROGRAMACIONCONCRETO.EXPORT_PDF");

        group.MapGet("/{code}", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new GetProgramacionConcretoByCodeQuery(code))))
        .WithName("GetProgramacionConcretoByCode")
        .RequireAuthorization("PROGRAMACIONCONCRETO.VIEW");

        group.MapGet("/ordenes-trabajo/{otCode}/lineas-disponibles", async (string otCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetLineasDisponiblesProgramacionConcretoQuery(otCode))))
        .WithName("GetLineasDisponiblesProgramacionConcreto")
        .RequireAuthorization("PROGRAMACIONCONCRETO.VIEW");

        group.MapPut("/{code}", async (string code, UpdateProgramacionConcretoRequest body, ISender sender) =>
            Results.Ok(await sender.Send(new UpdateProgramacionConcretoCommand(code, body))))
        .WithName("UpdateProgramacionConcreto")
        .RequireAuthorization("PROGRAMACIONCONCRETO.UPDATE");

        group.MapDelete("/{code}", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new AnularProgramacionConcretoCommand(code))))
        .WithName("AnularProgramacionConcreto")
        .RequireAuthorization("PROGRAMACIONCONCRETO.ANNUL");

        group.MapPost("/{code}/cerrar", async (string code, ISender sender) =>
            Results.Ok(await sender.Send(new CerrarProgramacionConcretoCommand(code))))
        .WithName("CerrarProgramacionConcreto")
        .RequireAuthorization("PROGRAMACIONCONCRETO.CLOSE");
    }
}
