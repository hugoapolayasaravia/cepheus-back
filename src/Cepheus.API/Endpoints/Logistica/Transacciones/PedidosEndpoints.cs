// Cepheus.API/Endpoints/Logistica/Transacciones/PedidosEndpoints.cs
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.ChangeEstadoPedido;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.ConsultaArticulo;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.CrearArticulos;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.CreatePedido;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.ExportPedidos;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.GetPedidoByCode;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.GetPedidosPaginated;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.Impresion;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.PedidoDetalles.CreatePedidoDetalle;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.PedidoDetalles.DeletePedidoDetalle;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.PedidoDetalles.GetPedidoDetalles;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.PedidoDetalles.UpdatePedidoDetalle;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.PendientesCompra;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.UpdatePedido;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.ValidarAprobacion;
using MediatR;

namespace Cepheus.API.Endpoints.Logistica.Transacciones
{
    public static class PedidosEndpoints
    {
        public static void MapPedidosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/logistica/transacciones/pedidos")
                .WithTags("Pedidos (Logística)")
                .RequireAuthorization();

            group.MapPost("/", async (CreatePedidoCommand command, ISender sender) =>
            {
                var result = await sender.Send(command);
                return Results.Created(
                    $"/api/logistica/transacciones/pedidos/{result.PlantaCode}/{result.Code}", result);
            })
            .WithName("CreatePedido")
            .RequireAuthorization("PEDIDOS.CREATE");

            group.MapGet("/paged", async (
                [AsParameters] GetPedidosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetPedidosPagedQueryString")
            .RequireAuthorization("PEDIDOS.VIEW");

            group.MapPost("/paged/body", async (
                GetPedidosPaginatedQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetPedidosPagedBody")
            .RequireAuthorization("PEDIDOS.VIEW");

            // GET export/excel y export/pdf (mismos filtros y orden que /paged, sin paginar)
            group.MapGet("/export/excel", async (
                [AsParameters] ExportPedidosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Excel;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportPedidosExcel")
            .RequireAuthorization("PEDIDOS.EXPORT_EXCEL");

            group.MapGet("/export/pdf", async (
                [AsParameters] ExportPedidosQuery query,
                ISender sender) =>
            {
                query.Format = ExportFormat.Pdf;
                var file = await sender.Send(query);
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithName("ExportPedidosPdf")
            .RequireAuthorization("PEDIDOS.EXPORT_PDF");

            // «Generar OC por Órdenes de Requisición» (legacy w_solicitud_articulos): líneas pendientes por artículo.
            group.MapGet("/pendientes-compra", async (
                [AsParameters] GetPedidosPendientesCompraQuery query,
                ISender sender) =>
            {
                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("GetPedidosPendientesCompra")
            .RequireAuthorization("PEDIDOS.VIEW");

            // Menú contextual de la grilla: consumos (últimos 12 meses) y compras históricas de un artículo.
            group.MapGet("/articulo/{codigoPlanta}/{codigoArticulo}/consumos", async (
                string codigoPlanta, string codigoArticulo, DateTime? hasta, ISender sender) =>
                Results.Ok(await sender.Send(new GetConsumosArticuloQuery(codigoPlanta, codigoArticulo, hasta))))
            .WithName("GetConsumosArticulo")
            .RequireAuthorization("PEDIDOS.VIEW");

            group.MapGet("/articulo/{codigoPlanta}/{codigoArticulo}/compras", async (
                string codigoPlanta, string codigoArticulo, ISender sender) =>
                Results.Ok(await sender.Send(new GetComprasArticuloQuery(codigoPlanta, codigoArticulo))))
            .WithName("GetComprasArticulo")
            .RequireAuthorization("PEDIDOS.VIEW");

            group.MapGet("/{codigoPlanta}/{codigo}", async (string codigoPlanta, string codigo, ISender sender) =>
            {
                var result = await sender.Send(new GetPedidoByCodeQuery(codigoPlanta, codigo));
                return Results.Ok(result);
            })
            .WithName("GetPedidoByCode")
            .RequireAuthorization("PEDIDOS.VIEW");

            group.MapPut("/{codigoPlanta}/{codigo}", async (
                string codigoPlanta, string codigo, UpdatePedidoCommand command, ISender sender) =>
            {
                if (!string.Equals(codigoPlanta, command.PlantaCode, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(codigo, command.Code, StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdatePedido")
            .RequireAuthorization("PEDIDOS.UPDATE");

            // Sin toggle-status: el ciclo de vida tiene 9 estados con
            // transiciones propias (ver ChangeEstadoPedidoCommandHandler).
            group.MapPatch("/{codigoPlanta}/{codigo}/estado", async (
                string codigoPlanta, string codigo, ChangeEstadoBody body, ISender sender) =>
            {
                var result = await sender.Send(new ChangeEstadoPedidoCommand(
                    codigoPlanta, codigo, body.NuevoEstado, body.AprobadorLogin, body.AprobadorClave));
                return Results.Ok(result);
            })
            .WithName("ChangeEstadoPedido")
            .RequireAuthorization("PEDIDOS.UPDATE");

            // Cuadro «Aprobación por usuario»: valida login/clave y que ese usuario pueda aprobar (no modifica nada).
            group.MapPost("/{codigoPlanta}/{codigo}/aprobacion/validar", async (
                string codigoPlanta, string codigo, ValidarAprobacionBody body, ISender sender) =>
            {
                var result = await sender.Send(new ValidarAprobacionPedidoQuery(codigoPlanta, codigo, body.Login, body.Clave));
                return Results.Ok(result);
            })
            .WithName("ValidarAprobacionPedido")
            .RequireAuthorization("PEDIDOS.UPDATE");

            // Líneas de detalle: reusan los permisos de Pedidos (mismo
            // criterio que ProveedorDirecciones/Trabajador* en RRHH).
            // Legacy ue_set_btn_grb_crear_articulos: crea (o enlaza, si el nombre ya existe) el artículo de las líneas de
            // descripción libre. Exige el permiso de crear artículos.
            group.MapPost("/{codigoPlanta}/{codigoPedido}/crear-articulos", async (
                string codigoPlanta,
                string codigoPedido,
                CrearArticulosPedidoBody body,
                ISender sender) =>
            {
                var result = await sender.Send(new CrearArticulosPedidoCommand(codigoPlanta, codigoPedido, body.Lineas));
                return Results.Ok(result);
            })
            .WithName("CrearArticulosPedido")
            .RequireAuthorization("ARTICULOS.CREATE");

            group.MapPost("/{codigoPlanta}/{codigoPedido}/detalles", async (
                string codigoPlanta, string codigoPedido, CreatePedidoDetalleLineaBody body, ISender sender) =>
            {
                var command = new CreatePedidoDetalleCommand(
                    codigoPlanta, codigoPedido, body.ArticuloCode, body.DescripcionArticulo,
                    body.UnidadMedidaCode, body.PrecioArticulo, body.CantidadArticulo, body.ProveedorCode);
                var result = await sender.Send(command);
                return Results.Created(
                    $"/api/logistica/transacciones/pedidos/{codigoPlanta}/{codigoPedido}", result);
            })
            .WithName("CreatePedidoDetalle")
            .RequireAuthorization("PEDIDOS.UPDATE");

            group.MapPut("/{codigoPlanta}/{codigoPedido}/detalles/{item:int}", async (
                string codigoPlanta, string codigoPedido, int item, UpdatePedidoDetalleCommand command, ISender sender) =>
            {
                if (!string.Equals(codigoPlanta, command.PlantaCode, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(codigoPedido, command.PedidoCode, StringComparison.OrdinalIgnoreCase) ||
                    item != command.ItemNumber)
                {
                    return Results.BadRequest("La clave de la ruta no coincide con la del cuerpo.");
                }

                var result = await sender.Send(command);
                return Results.Ok(result);
            })
            .WithName("UpdatePedidoDetalle")
            .RequireAuthorization("PEDIDOS.UPDATE");

            group.MapDelete("/{codigoPlanta}/{codigoPedido}/detalles/{item:int}", async (
                string codigoPlanta, string codigoPedido, int item, ISender sender) =>
            {
                var result = await sender.Send(new DeletePedidoDetalleCommand(codigoPlanta, codigoPedido, item));
                return Results.Ok(result);
            })
            .WithName("DeletePedidoDetalle")
            .RequireAuthorization("PEDIDOS.UPDATE");

            group.MapGet("/{codigoPlanta}/{codigoPedido}/detalles", async (
                    string codigoPlanta,
                    string codigoPedido,
                    ISender sender) =>
                            {
                                var result = await sender.Send(
                                    new GetPedidoDetallesQuery(codigoPlanta, codigoPedido));

                                return Results.Ok(result);
                            })
                .WithName("GetPedidoDetalles")
                .RequireAuthorization("PEDIDOS.VIEW");


            group.MapGet("/{codigoPlanta}/{codigoPedido}/impresion", async (
                string codigoPlanta,
                string codigoPedido,
                ISender sender) =>
                        {
                            var result = await sender.Send(
                                new GetPedidoImpresionQuery(codigoPlanta, codigoPedido));

                            return result is null
                                ? Results.NotFound()
                                : Results.Ok(result);
                        })
            .WithName("GetPedidoImpresion")
            .RequireAuthorization("PEDIDOS.VIEW");

        }

        public record ChangeEstadoBody(string NuevoEstado, string? AprobadorLogin = null, string? AprobadorClave = null);

        public record ValidarAprobacionBody(string? Login, string? Clave);

        public record CreatePedidoDetalleLineaBody(
            string? ArticuloCode,
            string DescripcionArticulo,
            string UnidadMedidaCode,
            decimal PrecioArticulo,
            decimal CantidadArticulo,
            string? ProveedorCode);
    }
}