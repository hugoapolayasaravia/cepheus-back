using Cepheus.Application.Features.Logistica.Maestros.EnlaceSubCentros;
using MediatR;

namespace Cepheus.API.Endpoints.Logistica.Maestros;

/// <summary>«Enlace de Sub Centro de Costos con Sub Familias / Artículos» (legacy: w_con_enlace_cuentas).</summary>
public static class EnlaceSubCentrosEndpoints
{
    public static void MapEnlaceSubCentrosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/logistica/maestros/enlace-subcentros")
            .WithTags("Enlace Sub Centro de Costos (Logística)")
            .RequireAuthorization();

        group.MapGet("/sub-centros", async (string? columna, string? dato, ISender sender) =>
            Results.Ok(await sender.Send(new GetEnlaceSubCentrosQuery(columna, dato))))
        .WithName("GetEnlaceSubCentros")
        .RequireAuthorization("SUBFAMILIAANEXOS.VIEW");

        group.MapGet("/anexos/{tipoAnexoCode}", async (string tipoAnexoCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetEnlaceAnexosQuery(tipoAnexoCode))))
        .WithName("GetEnlaceAnexos")
        .RequireAuthorization("SUBFAMILIAANEXOS.VIEW");

        group.MapGet("/sub-centros/{subCentroCode}/subfamilias", async (string subCentroCode, ISender sender) =>
            Results.Ok(await sender.Send(new GetEnlaceItemsQuery(subCentroCode, EnlaceModo.SubFamilias, null))))
        .WithName("GetEnlaceSubFamilias")
        .RequireAuthorization("SUBFAMILIAANEXOS.VIEW");

        group.MapGet("/sub-centros/{subCentroCode}/articulos", async (string subCentroCode, string? texto, ISender sender) =>
            Results.Ok(await sender.Send(new GetEnlaceItemsQuery(subCentroCode, EnlaceModo.Articulos, texto))))
        .WithName("GetEnlaceArticulos")
        .RequireAuthorization("ARTICULOANEXOS.VIEW");

        group.MapPut("/sub-centros/{subCentroCode}/subfamilias", async (
            string subCentroCode, GuardarEnlaceSubCentroRequest body, ISender sender) =>
                Results.Ok(await sender.Send(new GuardarEnlaceSubCentroCommand(
                    subCentroCode, EnlaceModo.SubFamilias, body.AnexoCode, body.Agregar, body.Quitar))))
        .WithName("GuardarEnlaceSubFamilias")
        .RequireAuthorization("SUBFAMILIAANEXOS.UPDATE");

        group.MapPut("/sub-centros/{subCentroCode}/articulos", async (
            string subCentroCode, GuardarEnlaceSubCentroRequest body, ISender sender) =>
                Results.Ok(await sender.Send(new GuardarEnlaceSubCentroCommand(
                    subCentroCode, EnlaceModo.Articulos, body.AnexoCode, body.Agregar, body.Quitar))))
        .WithName("GuardarEnlaceArticulos")
        .RequireAuthorization("ARTICULOANEXOS.UPDATE");

        group.MapPost("/sub-centros/{destino}/copiar-de/{origen}", async (string destino, string origen, ISender sender) =>
            Results.Ok(await sender.Send(new CopiarEnlaceSubCentroCommand(destino, origen))))
        .WithName("CopiarEnlaceSubCentro")
        .RequireAuthorization("SUBFAMILIAANEXOS.UPDATE");
    }
}
