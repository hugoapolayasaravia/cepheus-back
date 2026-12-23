using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.AnularCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ApproveCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ChangeCotizacionEstado;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.CreateCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.GetCotizacionByCode;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.GetCotizacionesPaginated;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.UpdateCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.BloquearCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.CopiarCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.DesbloquearCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ObservaCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ReferenciaCotizacion;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.VisarCotizacion;
using Cepheus.Application.Comun.Interfaces;
using Microsoft.AspNetCore.Authorization;
using MediatR;

namespace Cepheus.API.Endpoints.Facturacion.Transacciones
{
    public static class CotizacionesEndpoints
    {
        public static void MapCotizacionesEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/facturacion/transacciones/cotizaciones")
                .WithTags("Cotizaciones (Facturación)")
                .RequireAuthorization();

            group.MapPost("/", async (CreateCotizacionCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created(
                    $"/api/facturacion/transacciones/cotizaciones/{result.NegocioCode}/{result.Year}/{result.Month}/{result.Code}",
                    result);
            })
            .WithName("CreateCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetCotizacionesPaginatedQuery query, ISender sender,
                ICurrentUserService currentUser, IAuthorizationService authz, System.Security.Claims.ClaimsPrincipal principal) =>
            {
                await RestrictIfNeededAsync(query, currentUser, authz, principal);
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetCotizacionesVentaPagedQueryString")
            .RequireAuthorization("COTIZACIONESVENTA.VIEW");

            group.MapPost("/paged/body", async (
                GetCotizacionesPaginatedQuery query, ISender sender,
                ICurrentUserService currentUser, IAuthorizationService authz, System.Security.Claims.ClaimsPrincipal principal) =>
            {
                await RestrictIfNeededAsync(query, currentUser, authz, principal);
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetCotizacionesVentaPagedBody")
            .RequireAuthorization("COTIZACIONESVENTA.VIEW");

            group.MapGet("/{negocio}/{anio}/{mes}/{codigo}", async (
                string negocio, string anio, string mes, string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetCotizacionByCodeQuery(negocio, anio, mes, codigo));
                return Results.Ok(result);
            })
            .WithName("GetCotizacionVentaByCode")
            .RequireAuthorization("COTIZACIONESVENTA.VIEW");

            group.MapPut("/{negocio}/{anio}/{mes}/{codigo}", async (
                string negocio, string anio, string mes, string codigo,
                UpdateCotizacionCommand command, ISender sender) =>
            {
                if (negocio != command.NegocioCode || anio != command.Year || mes != command.Month || codigo != command.Code)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con el cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdateCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");

            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/aprobar", async (
                string negocio, string anio, string mes, string codigo, ISender sender) =>
            {
                var result = await sender.Send(new ApproveCotizacionCommand(negocio, anio, mes, codigo));
                return Results.Ok(result);
            })
            .WithName("ApproveCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.APPROVE");

            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/anular", async (
                string negocio, string anio, string mes, string codigo,
                AnularCotizacionRequestBody body, ISender sender) =>
            {
                var result = await sender.Send(new AnularCotizacionCommand(negocio, anio, mes, codigo, body.Reason));
                return Results.Ok(result);
            })
            .WithName("AnularCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.CANCEL");

            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/estado", async (
                string negocio, string anio, string mes, string codigo,
                ChangeCotizacionEstadoRequestBody body, ISender sender) =>
            {
                var result = await sender.Send(new ChangeCotizacionEstadoCommand(negocio, anio, mes, codigo, body.NuevoEstado));
                return Results.Ok(result);
            })
            .WithName("ChangeCotizacionVentaEstado")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");
            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/bloquear", async (
                string negocio, string anio, string mes, string codigo, ISender sender) =>
                Results.Ok(await sender.Send(new BloquearCotizacionCommand(negocio, anio, mes, codigo))))
            .WithName("BloquearCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");

            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/desbloquear", async (
                string negocio, string anio, string mes, string codigo, ISender sender) =>
                Results.Ok(await sender.Send(new DesbloquearCotizacionCommand(negocio, anio, mes, codigo))))
            .WithName("DesbloquearCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");

            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/visar", async (
                string negocio, string anio, string mes, string codigo,
                VisarCotizacionRequestBody body, ISender sender) =>
                Results.Ok(await sender.Send(new VisarCotizacionCommand(negocio, anio, mes, codigo, body.Indicator, body.Note))))
            .WithName("VisarCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.APPROVE");


            // Observa de Pretensado (3 etapas) — permiso «Revisa» (REVIEW), como en el legacy.
            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/observa", async (
                string negocio, string anio, string mes, string codigo,
                ObservaCotizacionRequestBody body, ISender sender) =>
                Results.Ok(await sender.Send(new ObservaCotizacionCommand(negocio, anio, mes, codigo, body.Note, body.Reiniciar))))
            .WithName("ObservaCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.REVIEW");

            // Botón «Ref.» de Pretensado: datos referenciales de la obra.
            group.MapPatch("/{negocio}/{anio}/{mes}/{codigo}/referencia", async (
                string negocio, string anio, string mes, string codigo,
                ReferenciaCotizacionRequestBody body, ISender sender) =>
                Results.Ok(await sender.Send(new ReferenciaCotizacionCommand(negocio, anio, mes, codigo,
                    body.Address, body.Contact, body.Phone, body.TecnicoCode, body.Note, body.VisitDate))))
            .WithName("ReferenciaCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.UPDATE");

            // Recotizar / Copiar. En Pretensado exige además el permiso REVIEW (botón «Revisa» del legacy).
            group.MapPost("/{negocio}/{anio}/{mes}/{codigo}/copiar", async (
                string negocio, string anio, string mes, string codigo,
                CopiarCotizacionRequestBody body, ISender sender,
                IAuthorizationService authz, System.Security.Claims.ClaimsPrincipal principal) =>
            {
                if (string.Equals(negocio, "PT", StringComparison.OrdinalIgnoreCase))
                {
                    var ok = await authz.AuthorizeAsync(principal, "COTIZACIONESVENTA.REVIEW");
                    if (!ok.Succeeded) return Results.Forbid();
                }
                var result = await sender.Send(new CopiarCotizacionCommand(negocio, anio, mes, codigo, body.Mode));
                return Results.Created(
                    $"/api/facturacion/transacciones/cotizaciones/{result.NegocioCode}/{result.Year}/{result.Month}/{result.Code}",
                    result);
            })
            .WithName("CopiarCotizacionVenta")
            .RequireAuthorization("COTIZACIONESVENTA.CREATE");
        }

        /// <summary>
        /// Sin el permiso COTIZACIONESVENTA.VIEW_ALL el usuario solo ve sus propias cotizaciones
        /// (las del ejecutivo vinculado a su usuario), como en el legacy.
        /// </summary>
        private static async Task RestrictIfNeededAsync(
            GetCotizacionesPaginatedQuery query, ICurrentUserService currentUser,
            IAuthorizationService authz, System.Security.Claims.ClaimsPrincipal principal)
        {
            var all = await authz.AuthorizeAsync(principal, "COTIZACIONESVENTA.VIEW_ALL");
            if (!all.Succeeded)
                query.RestrictToUser(currentUser.UserId ?? -1);
        }

        public record ObservaCotizacionRequestBody(string? Note, bool Reiniciar);
        public record ReferenciaCotizacionRequestBody(string? Address, string? Contact, string? Phone, string? TecnicoCode, string? Note, DateTime? VisitDate);
        public record VisarCotizacionRequestBody(string Indicator, string? Note);
        public record CopiarCotizacionRequestBody(string Mode);
        public record AnularCotizacionRequestBody(string Reason);
        public record ChangeCotizacionEstadoRequestBody(string NuevoEstado);
    }
}
