using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Reportes.SeguimientoOrdenCompra.GetReporteSeguimientoOrdenCompra;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.SeguimientoOrdenCompra.ExportReporteSeguimientoOrdenCompra;

/// <summary>Excel del Seguimiento de OC: reutiliza la consulta de la pantalla. Cada fila lleva toda la información (proveedor, orden, artículo).</summary>
public sealed class ExportReporteSeguimientoOrdenCompraQueryHandler
    : IRequestHandler<ExportReporteSeguimientoOrdenCompraQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteSeguimientoOrdenCompraQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteSeguimientoOrdenCompraQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteSeguimientoOrdenCompraQuery(
            r.PlantaCode, r.OrdenCompraCode, r.FechaDesde, r.FechaHasta, r.ProveedorCode, r.ArticuloCode, r.FamiliaCode, r.SubFamiliaCode), ct);

        var porArticulo = string.Equals(r.Vista?.Trim(), "A", StringComparison.OrdinalIgnoreCase);
        var resumen = porArticulo && !string.Equals(r.Tipo?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
        var f = datos.Filas;

        string[] cab;
        List<object?[]> filas;
        string nombre;

        if (resumen)
        {
            // Una fila por (orden, artículo, pedido): las Notas de Ingreso se suman.
            nombre = "seguimiento_oc_articulos_resumen";
            cab = new[] { "Artículo", "Descripción", "UM", "Stock actual", "Orden de compra", "F. proceso", "Moneda", "Estado", "Proveedor", "Nombre proveedor", "Pedido", "Cantidad comprada", "Cantidad recibida", "Precio unitario", "Cantidad N.I.", "Precio N.I.", "Total artículo" };
            filas = f.GroupBy(x => new { x.ArticuloCode, x.ArticuloNombre, x.UnidadMedidaCode, x.Stock, x.OrdenCompraCode, x.FechaRegistro, x.MonedaCode, x.Estado, x.ProveedorCode, x.ProveedorNombre, x.PedidoCode, x.CantidadOrdenada, x.CantidadEntregada, x.Precio })
                .OrderBy(g => g.Key.ArticuloCode, StringComparer.Ordinal).ThenBy(g => g.Key.OrdenCompraCode, StringComparer.Ordinal)
                .Select(g =>
                {
                    var cant = g.Sum(x => x.CantidadNotaIngreso);
                    var tot = g.Sum(x => x.TotalNotaIngreso);
                    return new object?[] { g.Key.ArticuloCode, g.Key.ArticuloNombre, g.Key.UnidadMedidaCode, g.Key.Stock, g.Key.OrdenCompraCode, g.Key.FechaRegistro.ToString("dd/MM/yyyy"), g.Key.MonedaCode, g.Key.Estado, g.Key.ProveedorCode, g.Key.ProveedorNombre, g.Key.PedidoCode, g.Key.CantidadOrdenada, g.Key.CantidadEntregada, g.Key.Precio, cant, cant == 0 ? 0m : ReporteRules.Redondear(tot / cant, 4), tot };
                }).ToList();
        }
        else
        {
            nombre = porArticulo ? "seguimiento_oc_articulos_detalle" : "seguimiento_oc_proveedores";
            cab = new[] { "Proveedor", "Nombre proveedor", "Orden de compra", "F. proceso", "Moneda", "Estado", "Pedido", "Artículo", "Descripción", "UM", "Stock actual", "Cantidad comprada", "Cantidad recibida", "Precio unitario", "Guía", "Nota de ingreso", "Cantidad N.I.", "Precio N.I.", "Total N.I." };
            var ordenadas = porArticulo
                ? f.OrderBy(x => x.ArticuloCode, StringComparer.Ordinal).ThenBy(x => x.OrdenCompraCode, StringComparer.Ordinal).ThenBy(x => x.NotaIngresoCode, StringComparer.Ordinal)
                : f.OrderBy(x => x.ProveedorCode, StringComparer.Ordinal).ThenBy(x => x.OrdenCompraCode, StringComparer.Ordinal).ThenBy(x => x.ArticuloCode, StringComparer.Ordinal).ThenBy(x => x.NotaIngresoCode, StringComparer.Ordinal);
            filas = ordenadas.Select(x => new object?[] { x.ProveedorCode, x.ProveedorNombre, x.OrdenCompraCode, x.FechaRegistro.ToString("dd/MM/yyyy"), x.MonedaCode, x.Estado, x.PedidoCode, x.ArticuloCode, x.ArticuloNombre, x.UnidadMedidaCode, x.Stock, x.CantidadOrdenada, x.CantidadEntregada, x.Precio, x.GuiaCode, x.NotaIngresoCode, x.CantidadNotaIngreso, x.PrecioNotaIngreso, x.TotalNotaIngreso }).ToList();
        }

        var filtros = new List<string> { $"Almacén {datos.PlantaCode}" };
        if (r.FechaDesde.HasValue && r.FechaHasta.HasValue) filtros.Add($"Del {r.FechaDesde:dd/MM/yyyy} al {r.FechaHasta:dd/MM/yyyy}");
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Seguimiento de Orden de Compra", nombre, cab, filas, filtros);
    }
}
