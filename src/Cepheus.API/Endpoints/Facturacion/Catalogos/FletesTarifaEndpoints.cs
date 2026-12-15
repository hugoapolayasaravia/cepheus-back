using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.CreateFleteTarifa;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.DeleteFleteTarifa;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.GetFleteTarifa;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.GetFletesTarifaPaginated;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.UpdateFleteTarifa;
using MediatR;

namespace Cepheus.API.Endpoints.Facturacion.Catalogos
{
    public static class FletesTarifaEndpoints
    {
        public static void MapFletesTarifaEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/facturacion/catalogos/fletes-tarifa")
                .WithTags("Tarifas de Flete (Facturación)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateFleteTarifaCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created(
                    $"/api/facturacion/catalogos/fletes-tarifa/{result.FleteCode}/{result.PlantaCode}/{result.ProductoTipoCode}/{result.ProductoCode}/{result.TransportistaCode}",
                    result);
            })
            .WithName("CreateFleteTarifa")
            .RequireAuthorization("FLETESTARIFA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetFletesTarifaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetFletesTarifaPagedQueryString")
            .RequireAuthorization("FLETESTARIFA.VIEW");

            group.MapPost("/paged/body", async (
                GetFletesTarifaPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetFletesTarifaPagedBody")
            .RequireAuthorization("FLETESTARIFA.VIEW");

            group.MapGet("/{fleteCode}/{plantaCode}/{tipoCode}/{productoCode}/{transportistaCode}", async (
                string fleteCode, string plantaCode, string tipoCode, string productoCode, string transportistaCode,
                ISender sender) =>
            {
                var result = await sender.Send(new GetFleteTarifaQuery(fleteCode, plantaCode, tipoCode, productoCode, transportistaCode));
                return Results.Ok(result);
            })
            .WithName("GetFleteTarifa")
            .RequireAuthorization("FLETESTARIFA.VIEW");

            group.MapPut("/{fleteCode}/{plantaCode}/{tipoCode}/{productoCode}/{transportistaCode}", async (
                string fleteCode, string plantaCode, string tipoCode, string productoCode, string transportistaCode,
                UpdateFleteTarifaCommand command, ISender sender) =>
            {
                if (fleteCode != command.FleteCode || plantaCode != command.PlantaCode ||
                    tipoCode != command.ProductoTipoCode || productoCode != command.ProductoCode ||
                    transportistaCode != command.TransportistaCode)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con el cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateFleteTarifa")
            .RequireAuthorization("FLETESTARIFA.UPDATE");

            group.MapDelete("/{fleteCode}/{plantaCode}/{tipoCode}/{productoCode}/{transportistaCode}", async (
                string fleteCode, string plantaCode, string tipoCode, string productoCode, string transportistaCode,
                ISender sender) =>
            {
                await sender.Send(new DeleteFleteTarifaCommand(fleteCode, plantaCode, tipoCode, productoCode, transportistaCode));
                return Results.NoContent();
            })
            .WithName("DeleteFleteTarifa")
            .RequireAuthorization("FLETESTARIFA.DELETE");
        }
    }
}
