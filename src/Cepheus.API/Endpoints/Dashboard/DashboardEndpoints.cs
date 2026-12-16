using Cepheus.Application.Features.Dashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Cepheus.API.Endpoints.Dashboard;

/// <summary>
/// Dashboard gerencial. Cada tablero es un «programa» con permisos propios (como un reporte): VIEW y EXPORT_EXCEL.
/// tablero = portada | abastecimiento | mantenimiento | inventario | consumo.
/// </summary>
public static class DashboardEndpoints
{
    private static string? Permiso(string tablero, string accion) => tablero.Trim().ToLowerInvariant() switch
    {
        "portada" => $"DASHPORTADA.{accion}",
        "abastecimiento" => $"DASHABASTECIMIENTO.{accion}",
        "mantenimiento" => $"DASHMANTENIMIENTO.{accion}",
        "inventario" => $"DASHINVENTARIO.{accion}",
        "consumo" => $"DASHCONSUMO.{accion}",
        _ => null
    };

    public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/dashboard").WithTags("Dashboard gerencial").RequireAuthorization();

        group.MapGet("/{tablero}", async (
            string tablero, string? periodo, string? plantaCode, string? moneda,
            ISender sender, IAuthorizationService auth, HttpContext http) =>
        {
            var permiso = Permiso(tablero, "VIEW");
            if (permiso is null) return Results.NotFound();
            if (!(await auth.AuthorizeAsync(http.User, null, permiso)).Succeeded) return Results.Forbid();
            return Results.Ok(await sender.Send(new GetDashboardQuery(tablero, periodo, plantaCode, moneda)));
        })
        .WithName("GetDashboard");

        group.MapGet("/{tablero}/excel", async (
            string tablero, string? periodo, string? plantaCode, string? moneda,
            ISender sender, IAuthorizationService auth, HttpContext http) =>
        {
            var permiso = Permiso(tablero, "EXPORT_EXCEL");
            if (permiso is null) return Results.NotFound();
            if (!(await auth.AuthorizeAsync(http.User, null, permiso)).Succeeded) return Results.Forbid();
            var file = await sender.Send(new ExportDashboardQuery(tablero, periodo, plantaCode, moneda));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportDashboard");
    }
}
