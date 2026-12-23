using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.CreateCotizacionAccion;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.DeleteCotizacionAccion;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.GetCotizacionAccionesByCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.UpdateCotizacionAccion;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;

namespace Cepheus.API.Endpoints.Facturacion.Transacciones
{
    /// <summary>Pestaña "Acciones" de la cotización: seguimiento comercial (legacy CotizacionAcciones).</summary>
    public static class CotizacionAccionesEndpoints
    {
        public static void MapCotizacionAccionesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/facturacion/transacciones/cotizaciones/{negocio}/{anio}/{mes}/{codigo}/acciones")
                .WithTags("Cotizaciones - Acciones (Facturación)")
                .RequireAuthorization();

            group.MapGet("/", async (
                string negocio, string anio, string mes, string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetCotizacionAccionesByCotizacionQuery(negocio, anio, mes, codigo));
                return Results.Ok(result);
            })
            .WithName("GetCotizacionVentaAcciones")
            .RequireAuthorization("COTIZACIONESVENTA.VIEW");

            group.MapPost("/", async (
                string negocio, string anio, string mes, string codigo,
                CotizacionAccionBody body, ISender sender) =>
            {
                var result = await sender.Send(new CreateCotizacionAccionCommand(
                    negocio, anio, mes, codigo, body.Description, body.Status));
                return Results.Created(
                    $"/api/facturacion/transacciones/cotizaciones/{negocio}/{anio}/{mes}/{codigo}/acciones/{result.Sequence}",
                    result);
            })
            .WithName("CreateCotizacionVentaAccion")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");

            group.MapPut("/{sequence:int}", async (
                string negocio, string anio, string mes, string codigo, int sequence,
                UpdateCotizacionAccionBody body, ISender sender) =>
            {
                var result = await sender.Send(new UpdateCotizacionAccionCommand(
                    negocio, anio, mes, codigo, sequence, body.Description, body.Status, body.RowVersion));
                return Results.Ok(result);
            })
            .WithName("UpdateCotizacionVentaAccion")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");

            group.MapDelete("/{sequence:int}", async (
                string negocio, string anio, string mes, string codigo, int sequence, ISender sender) =>
            {
                await sender.Send(new DeleteCotizacionAccionCommand(negocio, anio, mes, codigo, sequence));
                return Results.NoContent();
            })
            .WithName("DeleteCotizacionVentaAccion")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");
        }

        public record CotizacionAccionBody(string Description, EstadoAccionCotizacion? Status);

        public record UpdateCotizacionAccionBody(string Description, EstadoAccionCotizacion Status, byte[] RowVersion);
    }
}
