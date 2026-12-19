using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.CreateRentaQuintaParametro;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.ExportRentaQuintaParametros;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.GetRentaQuintaParametroById;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.GetRentaQuintaParametrosPaginated;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.ToggleRentaQuintaParametroStatus;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.UpdateRentaQuintaParametro;
using MediatR;

namespace Cepheus.API.Endpoints.Rrhh.Catalogos
{
    public static class RentaQuintaParametrosEndpoints
    {
        public static void MapRentaQuintaParametrosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/rrhh/catalogos/renta-quinta-parametros")
                .WithTags("RentaQuintaParametros (RRHH)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateRentaQuintaParametroCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created($"/api/rrhh/catalogos/renta-quinta-parametros/{result.Id}", result);
            })
            .WithName("CreateRentaQuintaParametro")
            .RequireAuthorization("RENTAQUINTAPARAM.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetRentaQuintaParametrosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetRentaQuintaParametrosPagedQueryString")
            .RequireAuthorization("RENTAQUINTAPARAM.VIEW");

            group.MapPost("/paged/body", async (
                GetRentaQuintaParametrosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetRentaQuintaParametrosPagedBody")
            .RequireAuthorization("RENTAQUINTAPARAM.VIEW");

            group.MapGet("/export/excel", async (
                [AsParameters] ExportRentaQuintaParametrosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportRentaQuintaParametrosExcel")
            .RequireAuthorization("RENTAQUINTAPARAM.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportRentaQuintaParametrosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportRentaQuintaParametrosPdf")
            .RequireAuthorization("RENTAQUINTAPARAM.EXPORT_PDF");

            group.MapGet("/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new GetRentaQuintaParametroByIdQuery(id));
                return Results.Ok(result);
            })
            .WithName("GetRentaQuintaParametroById")
            .RequireAuthorization("RENTAQUINTAPARAM.VIEW");

            group.MapPut("/{id:int}", async (int id, UpdateRentaQuintaParametroCommand command, ISender sender) =>
            {
                if (id != command.Id)
                {
                    return Results.BadRequest("El identificador de la ruta no coincide con el del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateRentaQuintaParametro")
            .RequireAuthorization("RENTAQUINTAPARAM.UPDATE");

            group.MapPatch("/{id:int}/toggle-status", async (int id, ISender sender) =>
            {
                var isActive = await sender.Send(new ToggleRentaQuintaParametroStatusCommand(id));
                return Results.Ok(new { IsActive = isActive });
            })
            .WithName("ToggleRentaQuintaParametroStatus")
            .RequireAuthorization("RENTAQUINTAPARAM.UPDATE");
        }
    }
}
