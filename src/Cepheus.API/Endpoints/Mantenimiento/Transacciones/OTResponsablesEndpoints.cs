using Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.CreateOTResponsable;
using Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.DeleteOTResponsable;
using Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.GetOTObreros;
using Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.GetOTResponsablesByOrdenTrabajo;
using Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.UpdateOTResponsable;
using MediatR;

namespace Cepheus.API.Endpoints.Mantenimiento.Transacciones
{
    public static class OTResponsablesEndpoints
    {
        public static void MapOTResponsablesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/mantenimiento/transacciones/ot-responsables")
                .WithTags("OT - Responsables (Mantenimiento)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateOTResponsableCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created(
                    $"/api/mantenimiento/transacciones/ot-responsables/{result.PlantaCode}/{result.OrdenTrabajoCode}", result);
            })
            .WithName("CreateOTResponsable")
            .RequireAuthorization("ORDENESTRABAJO.UPDATE");

            // Ayuda de personal: solo OBREROS de RRHH, con su básico.
            group.MapGet("/obreros", async (string? search, int? pageNumber, int? pageSize, ISender sender) =>
                Results.Ok(await sender.Send(new GetOTObrerosQuery(search, pageNumber ?? 1, pageSize ?? 8))))
            .WithName("GetOTObreros")
            .RequireAuthorization("ORDENESTRABAJO.VIEW");

            group.MapGet("/obreros/{codigo}", async (string codigo, ISender sender) =>
            {
                var r = await sender.Send(new GetOTObreroByCodeQuery(codigo));
                return r is null ? Results.NotFound() : Results.Ok(r);
            })
            .WithName("GetOTObreroByCode")
            .RequireAuthorization("ORDENESTRABAJO.VIEW");

            group.MapGet("/{codigoPlanta}/{codigoOrden}", async (
                string codigoPlanta, string codigoOrden, ISender sender) =>
            {
                var result = await sender.Send(new GetOTResponsablesByOrdenTrabajoQuery(codigoPlanta, codigoOrden));
                return Results.Ok(result);
            })
            .WithName("GetOTResponsablesByOrdenTrabajo")
            .RequireAuthorization("ORDENESTRABAJO.VIEW");

            group.MapPut("/{codigoPlanta}/{codigoOrden}/{codigoTrabajador}/{fechaProceso}", async (
                string codigoPlanta, string codigoOrden, string codigoTrabajador, DateTime fechaProceso,
                UpdateOTResponsableCommand command, ISender sender) =>
            {
                if (!string.Equals(codigoPlanta, command.PlantaCode, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(codigoOrden, command.OrdenTrabajoCode, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(codigoTrabajador, command.TrabajadorCode, StringComparison.OrdinalIgnoreCase) ||
                    fechaProceso.Date != command.FechaProceso.Date)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateOTResponsable")
            .RequireAuthorization("ORDENESTRABAJO.UPDATE");

            group.MapDelete("/{codigoPlanta}/{codigoOrden}/{codigoTrabajador}/{fechaProceso}", async (
                string codigoPlanta, string codigoOrden, string codigoTrabajador, DateTime fechaProceso, ISender sender) =>
            {
                await sender.Send(new DeleteOTResponsableCommand(codigoPlanta, codigoOrden, fechaProceso, codigoTrabajador));
                return Results.NoContent();
            })
            .WithName("DeleteOTResponsable")
            .RequireAuthorization("ORDENESTRABAJO.UPDATE");
        }
    }
}
