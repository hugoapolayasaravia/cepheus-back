using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.CreateRentaQuintaTramo;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.ExportRentaQuintaTramos;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.GetRentaQuintaTramoById;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.GetRentaQuintaTramosPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.ToggleRentaQuintaTramoStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.UpdateRentaQuintaTramo;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class RentaQuintaTramosEndpoints
    {
        public static void MapRentaQuintaTramosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/renta-quinta-tramos")
                .WithTags("RentaQuintaTramos (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateRentaQuintaTramoCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/renta-quinta-tramos/{result.Id}", result);
            })
            .WithName("CreateRentaQuintaTramo")
            .RequireAuthorization("RENTAQUINTATRAMOS.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetRentaQuintaTramosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetRentaQuintaTramosPagedQueryString")
            .RequireAuthorization("RENTAQUINTATRAMOS.VIEW");

            group.MapPost("/paged/body", async (
                GetRentaQuintaTramosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetRentaQuintaTramosPagedBody")
            .RequireAuthorization("RENTAQUINTATRAMOS.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportRentaQuintaTramosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportRentaQuintaTramosExcel")
            .RequireAuthorization("RENTAQUINTATRAMOS.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportRentaQuintaTramosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportRentaQuintaTramosPdf")
            .RequireAuthorization("RENTAQUINTATRAMOS.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetRentaQuintaTramoByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetRentaQuintaTramoById")
            .RequireAuthorization("RENTAQUINTATRAMOS.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateRentaQuintaTramoCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("El identificador de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateRentaQuintaTramo")
            .RequireAuthorization("RENTAQUINTATRAMOS.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleRentaQuintaTramoStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleRentaQuintaTramoStatus")
            .RequireAuthorization("RENTAQUINTATRAMOS.UPDATE");
        }
    }
}
