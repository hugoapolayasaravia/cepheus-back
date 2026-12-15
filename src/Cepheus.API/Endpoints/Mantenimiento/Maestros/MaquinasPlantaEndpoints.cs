using Cepheus.Application.Features.Mantenimiento.Maestros.MaquinasPlanta;
using MediatR;

namespace Cepheus.API.Endpoints.Mantenimiento.Maestros;

public static class MaquinasPlantaEndpoints
{
    public static void MapMaquinasPlantaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/mantenimiento/maestros/stock-maquinas")
            .WithTags("Stock de máquinas y herramientas por almacén")
            .RequireAuthorization();

        // Pestaña "Stocks - Almacén" del maestro de máquinas (permisos del propio maestro: MAQUINAS).
        group.MapGet("/maquina/{maquinaCode}", async (string maquinaCode, ISender sender) =>
            Results.Ok(await sender.Send(new ListStockPorMaquinaQuery(maquinaCode))))
        .WithName("ListStockPorMaquina")
        .RequireAuthorization("MAQUINAS.VIEW");

        group.MapPut("/maquina/{maquinaCode}/{plantaCode}", async (
            string maquinaCode, string plantaCode, SetMaquinaPlantaStockRequest body, ISender sender) =>
            Results.Ok(await sender.Send(new SetMaquinaPlantaStockCommand(plantaCode, maquinaCode, body.Cantidad))))
        .WithName("SetStockPorMaquina")
        .RequireAuthorization("MAQUINAS.UPDATE");

        group.MapGet("/{plantaCode}", async (string plantaCode, ISender sender) =>
            Results.Ok(await sender.Send(new ListMaquinasPlantaQuery(plantaCode))))
        .WithName("ListMaquinasPlanta")
        .RequireAuthorization("STOCKMAQUINAS.VIEW");

        group.MapPut("/{plantaCode}/{maquinaCode}", async (
            string plantaCode, string maquinaCode, SetMaquinaPlantaStockRequest body, ISender sender) =>
            Results.Ok(await sender.Send(new SetMaquinaPlantaStockCommand(plantaCode, maquinaCode, body.Cantidad))))
        .WithName("SetMaquinaPlantaStock")
        .RequireAuthorization("STOCKMAQUINAS.UPDATE");
    }
}
