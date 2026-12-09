using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Reportes.Pedidos.GetReportePedidosDetalle;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Pedidos.ExportReportePedidos;

/// <summary>Excel de Pedidos: reutiliza la consulta de la pantalla (GetReportePedidosDetalle).</summary>
public sealed class ExportReportePedidosQueryHandler : IRequestHandler<ExportReportePedidosQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReportePedidosQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReportePedidosQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReportePedidosDetalleQuery(
            r.PlantaCode, r.SubCentroCostoCode, r.EstadoCode, r.FechaDesde, r.FechaHasta, r.Usuario, r.TipoPedidoCode, r.TipoValeCode), ct);

        var detalle = string.Equals(r.Vista?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
        string[] cab;
        List<object?[]> filas;

        if (detalle)
        {
            cab = new[] { "Planta", "Pedido", "F. registro", "F. entrega", "Tipo de pedido", "Trámite", "Sub centro de costo", "O.T.", "Usuario", "Aprobado por", "Estado", "Observaciones", "Artículo", "Descripción", "UM", "O.C.", "Cantidad", "Estado detalle" };
            filas = datos.Filas.Select(x => new object?[]
            {
                x.PlantaCode, x.PedidoCode, x.FechaRegistro.ToString("dd/MM/yyyy"), x.FechaEntrega.ToString("dd/MM/yyyy"),
                x.TipoPedidoNombre, x.TramiteNombre, x.SubCentroCostoNombre, x.OrdenTrabajoCode, x.Usuario, x.AprobadoPor,
                x.Estado, x.Observaciones, x.ArticuloCode, x.DescripcionArticulo, x.UnidadMedidaCode, x.OrdenCompraCode,
                x.Cantidad, x.EstadoDetalle
            }).ToList();
        }
        else
        {
            cab = new[] { "Planta", "Pedido", "F. registro", "F. entrega", "Tipo de pedido", "Trámite", "Sub centro de costo", "O.T.", "Usuario", "Aprobado por", "Estado", "Observaciones", "Artículos" };
            filas = datos.Filas.GroupBy(x => new { x.PlantaCode, x.PedidoCode })
                .Select(g =>
                {
                    var x = g.First();
                    return new object?[]
                    {
                        x.PlantaCode, x.PedidoCode, x.FechaRegistro.ToString("dd/MM/yyyy"), x.FechaEntrega.ToString("dd/MM/yyyy"),
                        x.TipoPedidoNombre, x.TramiteNombre, x.SubCentroCostoNombre, x.OrdenTrabajoCode, x.Usuario, x.AprobadoPor,
                        x.Estado, x.Observaciones, g.Count(y => y.ArticuloCode != null)
                    };
                }).ToList();
        }

        var filtros = new List<string> { $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Pedidos", detalle ? "pedidos_detalle" : "pedidos_resumen", cab, filas, filtros);
    }
}
