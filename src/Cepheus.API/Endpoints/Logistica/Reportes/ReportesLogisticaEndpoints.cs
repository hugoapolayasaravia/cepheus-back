using Cepheus.Application.Features.Logistica.Reportes.Ajustes.ExportReporteAjustesInventario;
using Cepheus.Application.Features.Logistica.Reportes.Ajustes.GetReporteAjustesInventario;
using Cepheus.Application.Features.Logistica.Reportes.Compras.ExportReporteCompras;
using Cepheus.Application.Features.Logistica.Reportes.Compras.GetReporteCompras;
using Cepheus.Application.Features.Logistica.Reportes.ComprasAdm.ExportReporteComprasAdm;
using Cepheus.Application.Features.Logistica.Reportes.ComprasAdm.GetReporteComprasAdm;
using Cepheus.Application.Features.Logistica.Reportes.Consumos.ExportReporteConsumosProcesados;
using Cepheus.Application.Features.Logistica.Reportes.Consumos.GetReporteConsumosProcesados;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosAnexos.ExportReporteConsumosAnexos;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosAnexos.GetReporteConsumosAnexos;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosCentroCostoArticulos.ExportReporteConsumosCentroCostoArticulos;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosCentroCostoArticulos.GetReporteConsumosCentroCostoArticulos;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosFrecuencia.ExportReporteConsumosFrecuencia;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosFrecuencia.GetReporteConsumosFrecuencia;
using Cepheus.Application.Features.Logistica.Reportes.InventarioPermanente.ExportReporteInventarioPermanenteValorizado;
using Cepheus.Application.Features.Logistica.Reportes.InventarioPermanente.GetReporteInventarioPermanenteValorizado;
using Cepheus.Application.Features.Logistica.Reportes.Pedidos.ExportReportePedidos;
using Cepheus.Application.Features.Logistica.Reportes.Pedidos.GetReportePedidosDetalle;
using Cepheus.Application.Features.Logistica.Reportes.SeguimientoOrdenCompra.ExportReporteSeguimientoOrdenCompra;
using Cepheus.Application.Features.Logistica.Reportes.SeguimientoOrdenCompra.GetReporteSeguimientoOrdenCompra;
using MediatR;

namespace Cepheus.API.Endpoints.Logistica.Reportes;

public static class ReportesLogisticaEndpoints
{
    public static void MapReportesLogisticaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/logistica/reportes")
            .WithTags("Reportes (Logística)")
            .RequireAuthorization();

        // Compras: Notas de Ingreso y/o Órdenes de Servicio procesadas, en soles.
        // atencion: T (todos), N (Notas de Ingreso), S (Órdenes de Servicio).
        group.MapGet("/compras", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta,
            string? atencion, string? proveedorCode, string? comprobanteCode,
            string? ordenarPor, bool? descendente, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteComprasQuery(
                    plantaCode, fechaDesde, fechaHasta, atencion, proveedorCode, comprobanteCode,
                    ordenarPor, descendente ?? false))))
        .WithName("GetReporteCompras")
        .RequireAuthorization("REPORTECOMPRAS.VIEW");

        // Excel (.xlsx) del reporte de Compras: mismos filtros, vista (R/D) y orden (01..08) de la pantalla.
        group.MapGet("/compras/export/excel", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta,
            string? atencion, string? proveedorCode, string? comprobanteCode,
            string? vista, string? orden, bool? descendente, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteComprasQuery(
                plantaCode, fechaDesde, fechaHasta, atencion, proveedorCode, comprobanteCode,
                vista, orden, descendente ?? false));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteComprasExcel")
        .RequireAuthorization("REPORTECOMPRAS.EXPORT_EXCEL");

        // Consumos procesados: Vales de Salida y salidas por Orden de Servicio.
        // tipoFecha: E (entrega), S (proceso), A (aprobación). fuente: T, N (vales), S (órdenes de servicio).
        group.MapGet("/consumos-procesados", async (
            string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? tipoFecha,
            string? centroCostoCode, string? subCentroCostoCode, string? tipoValeCode, string? fuente,
            string? plantaAfectadaCode, string? familiaCode, string? subFamiliaCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteConsumosProcesadosQuery(
                    plantaCode, fechaDesde, fechaHasta, tipoFecha, centroCostoCode, subCentroCostoCode,
                    tipoValeCode, fuente, plantaAfectadaCode, familiaCode, subFamiliaCode))))
        .WithName("GetReporteConsumosProcesados")
        .RequireAuthorization("REPORTECONSUMOS.VIEW");

        // Excel (.xlsx) de Consumos: mismos filtros y formato (vista 1..4) de la pantalla.
        group.MapGet("/consumos-procesados/export/excel", async (
            string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? tipoFecha,
            string? centroCostoCode, string? subCentroCostoCode, string? tipoValeCode, string? fuente,
            string? plantaAfectadaCode, string? familiaCode, string? subFamiliaCode, string? vista, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteConsumosProcesadosQuery(
                plantaCode, fechaDesde, fechaHasta, tipoFecha, centroCostoCode, subCentroCostoCode,
                tipoValeCode, fuente, plantaAfectadaCode, familiaCode, subFamiliaCode, vista));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteConsumosProcesadosExcel")
        .RequireAuthorization("REPORTECONSUMOS.EXPORT_EXCEL");

        // Consumo por centro de costo, subcentro y artículo (reemplaza los dos reportes legacy duplicados).
        group.MapGet("/consumos-centro-costo-articulos", async (
            string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? tipoFecha,
            string? centroCostoCode, string? subCentroCostoCode, string? articuloCode,
            string? familiaCode, string? subFamiliaCode, string? trabajadorCode, string? tipoValeCode,
            int? estadoDetalleCode, int? estadoCode, string? plantaAfectadaCode, string? tipoOrdenCode,
            string? fuente, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteConsumosCentroCostoArticulosQuery(
                    plantaCode, fechaDesde, fechaHasta, tipoFecha, centroCostoCode, subCentroCostoCode,
                    articuloCode, familiaCode, subFamiliaCode, trabajadorCode, tipoValeCode,
                    estadoDetalleCode, estadoCode, plantaAfectadaCode, tipoOrdenCode, fuente))))
        .WithName("GetReporteConsumosCentroCostoArticulos")
        .RequireAuthorization("REPORTECONSUMOSART.VIEW");

        // Excel (.xlsx) de Listado de Vales (formato=V) y Consumo por Artículo (formato=A); vista 1 = Artículos, 2 = Familias y Sub Familias.
        group.MapGet("/consumos-centro-costo-articulos/export/excel", async (
            string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? tipoFecha,
            string? centroCostoCode, string? subCentroCostoCode, string? articuloCode,
            string? familiaCode, string? subFamiliaCode, string? trabajadorCode, string? tipoValeCode,
            int? estadoDetalleCode, int? estadoCode, string? plantaAfectadaCode, string? tipoOrdenCode,
            string? fuente, string? formato, string? vista, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteConsumosCentroCostoArticulosQuery(
                plantaCode, fechaDesde, fechaHasta, tipoFecha, centroCostoCode, subCentroCostoCode,
                articuloCode, familiaCode, subFamiliaCode, trabajadorCode, tipoValeCode,
                estadoDetalleCode, estadoCode, plantaAfectadaCode, tipoOrdenCode, fuente, formato, vista));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteConsumosCentroCostoArticulosExcel")
        .RequireAuthorization("REPORTECONSUMOSART.EXPORT_EXCEL");

        // Orden de Pedidos con detalle.
        group.MapGet("/pedidos", async (
            string? plantaCode, string? subCentroCostoCode, int? estadoCode,
            DateTime fechaDesde, DateTime fechaHasta, string? usuario, string? tipoPedidoCode, string? tipoValeCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetReportePedidosDetalleQuery(
                    plantaCode, subCentroCostoCode, estadoCode, fechaDesde, fechaHasta, usuario, tipoPedidoCode, tipoValeCode))))
        .WithName("GetReportePedidosDetalle")
        .RequireAuthorization("REPORTEPEDIDOS.VIEW");

        // Excel (.xlsx) de Pedidos. vista: R = Resumen, D = Detalle.
        group.MapGet("/pedidos/export/excel", async (
            string? plantaCode, string? subCentroCostoCode, int? estadoCode,
            DateTime fechaDesde, DateTime fechaHasta, string? usuario, string? tipoPedidoCode, string? tipoValeCode, string? vista, ISender sender) =>
        {
            var file = await sender.Send(new ExportReportePedidosQuery(
                plantaCode, subCentroCostoCode, estadoCode, fechaDesde, fechaHasta, usuario, tipoPedidoCode, tipoValeCode, vista));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReportePedidosExcel")
        .RequireAuthorization("REPORTEPEDIDOS.EXPORT_EXCEL");

        // Ajustes de Inventario procesados. tipo: T, Sobrante, Faltante.
        group.MapGet("/ajustes-inventario", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? tipo, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteAjustesInventarioQuery(
                    plantaCode, fechaDesde, fechaHasta, tipo))))
        .WithName("GetReporteAjustesInventario")
        .RequireAuthorization("REPORTEAJUSTES.VIEW");

        // Excel (.xlsx) de Ajustes de Inventario. vista: R = Resumen, D = Detalle.
        group.MapGet("/ajustes-inventario/export/excel", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? tipo, string? vista, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteAjustesInventarioQuery(plantaCode, fechaDesde, fechaHasta, tipo, vista));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteAjustesInventarioExcel")
        .RequireAuthorization("REPORTEAJUSTES.EXPORT_EXCEL");

        // Compras Adm: Órdenes de Servicio con fecha de pago (planta OF por defecto).
        group.MapGet("/compras-adm", async (
            string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? proveedorCode,
            string? comprobanteCode, string? compradorCode, int? estadoCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteComprasAdmQuery(
                    plantaCode, fechaDesde, fechaHasta, proveedorCode, comprobanteCode, compradorCode, estadoCode))))
        .WithName("GetReporteComprasAdm")
        .RequireAuthorization("REPORTECOMPRASADM.VIEW");

        // Excel (.xlsx) de Compras Adm. vista: R = Resumen, D = Detalle.
        group.MapGet("/compras-adm/export/excel", async (
            string? plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? proveedorCode,
            string? comprobanteCode, string? compradorCode, int? estadoCode, string? vista, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteComprasAdmQuery(
                plantaCode, fechaDesde, fechaHasta, proveedorCode, comprobanteCode, compradorCode, estadoCode, vista));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteComprasAdmExcel")
        .RequireAuthorization("REPORTECOMPRASADM.EXPORT_EXCEL");

        // Seguimiento de Orden de Compra: pedido de origen, notas de ingreso y stock por artículo.
        group.MapGet("/seguimiento-orden-compra", async (
            string plantaCode, string? ordenCompraCode, DateTime? fechaDesde, DateTime? fechaHasta,
            string? proveedorCode, string? articuloCode, string? familiaCode, string? subFamiliaCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteSeguimientoOrdenCompraQuery(
                    plantaCode, ordenCompraCode, fechaDesde, fechaHasta, proveedorCode, articuloCode,
                    familiaCode, subFamiliaCode))))
        .WithName("GetReporteSeguimientoOrdenCompra")
        .RequireAuthorization("REPORTESEGUIMIENTOOC.VIEW");

        // Excel (.xlsx) del Seguimiento de OC. vista: P = Proveedor, A = Artículo; tipo (solo A): R = Resumen, D = Detalle.
        group.MapGet("/seguimiento-orden-compra/export/excel", async (
            string plantaCode, string? ordenCompraCode, DateTime? fechaDesde, DateTime? fechaHasta,
            string? proveedorCode, string? articuloCode, string? familiaCode, string? subFamiliaCode,
            string? vista, string? tipo, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteSeguimientoOrdenCompraQuery(
                plantaCode, ordenCompraCode, fechaDesde, fechaHasta, proveedorCode, articuloCode,
                familiaCode, subFamiliaCode, vista, tipo));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteSeguimientoOrdenCompraExcel")
        .RequireAuthorization("REPORTESEGUIMIENTOOC.EXPORT_EXCEL");

        // Consumos por frecuencia: cantidad y precio promedio por mes y artículo.
        group.MapGet("/consumos-frecuencia", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta,
            string? familiaCode, string? subFamiliaCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteConsumosFrecuenciaQuery(
                    plantaCode, fechaDesde, fechaHasta, familiaCode, subFamiliaCode))))
        .WithName("GetReporteConsumosFrecuencia")
        .RequireAuthorization("REPORTECONSUMOSFRE.VIEW");

        // Excel (.xlsx) de Consumos por Frecuencia: un artículo por fila y un mes por columna.
        group.MapGet("/consumos-frecuencia/export/excel", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta,
            string? familiaCode, string? subFamiliaCode, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteConsumosFrecuenciaQuery(plantaCode, fechaDesde, fechaHasta, familiaCode, subFamiliaCode));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteConsumosFrecuenciaExcel")
        .RequireAuthorization("REPORTECONSUMOSFRE.EXPORT_EXCEL");

        // Inventario permanente valorizado (Kardex de todos los artículos). resumen=true: un renglón por artículo.
        group.MapGet("/inventario-permanente-valorizado", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? familiaCode,
            string? familiaHastaCode, string? subFamiliaCode, string? subFamilia2Code, bool? resumen, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteInventarioPermanenteValorizadoQuery(
                    plantaCode, fechaDesde, fechaHasta, familiaCode, familiaHastaCode,
                    subFamiliaCode, subFamilia2Code, resumen ?? false))))
        .WithName("GetReporteInventarioPermanenteValorizado")
        .RequireAuthorization("REPORTEINVENTARIOPER.VIEW");

        // Excel (.xlsx) del Inventario Permanente Valorizado. vista: R = Resumen, D = Detalle.
        group.MapGet("/inventario-permanente-valorizado/export/excel", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? familiaCode,
            string? familiaHastaCode, string? subFamiliaCode, string? subFamilia2Code, string? vista, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteInventarioPermanenteValorizadoQuery(
                plantaCode, fechaDesde, fechaHasta, familiaCode, familiaHastaCode, subFamiliaCode, subFamilia2Code, vista));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteInventarioPermanenteValorizadoExcel")
        .RequireAuthorization("REPORTEINVENTARIOPER.EXPORT_EXCEL");

        // Consumos x Anexos (consumo gerencial): cuenta contable y anexo por subcentro + subfamilia.
        group.MapGet("/consumos-anexos", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? accountingAccountCode,
            string? accountingAttachmentTypeCode, string? accountingAttachmentCode, string? centroCostoCode,
            string? subCentroCostoCode, string? plantaAfectadaCode, ISender sender) =>
                Results.Ok(await sender.Send(new GetReporteConsumosAnexosQuery(
                    plantaCode, fechaDesde, fechaHasta, accountingAccountCode, accountingAttachmentTypeCode,
                    accountingAttachmentCode, centroCostoCode, subCentroCostoCode, plantaAfectadaCode))))
        .WithName("GetReporteConsumosAnexos")
        .RequireAuthorization("REPORTECONSUMOSANE.VIEW");

        // Excel (.xlsx) de Consumos x Anexos. vista: A = Anexos, D = Artículos.
        group.MapGet("/consumos-anexos/export/excel", async (
            string plantaCode, DateTime fechaDesde, DateTime fechaHasta, string? accountingAccountCode,
            string? accountingAttachmentTypeCode, string? accountingAttachmentCode, string? centroCostoCode,
            string? subCentroCostoCode, string? plantaAfectadaCode, string? vista, ISender sender) =>
        {
            var file = await sender.Send(new ExportReporteConsumosAnexosQuery(
                plantaCode, fechaDesde, fechaHasta, accountingAccountCode, accountingAttachmentTypeCode,
                accountingAttachmentCode, centroCostoCode, subCentroCostoCode, plantaAfectadaCode, vista));
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithName("ExportReporteConsumosAnexosExcel")
        .RequireAuthorization("REPORTECONSUMOSANE.EXPORT_EXCEL");

    }
}
