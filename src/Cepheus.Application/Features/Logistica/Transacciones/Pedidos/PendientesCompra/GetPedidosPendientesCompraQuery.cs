using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.PendientesCompra;

/// <summary>
/// Líneas de requisición pendientes de atender (legacy: SP Logi_sp_Listado_PedidosArticulos_Generacion_Lotes,
/// ventana w_solicitud_articulos «Generación de Ordenes de Compra por Orden de Requisición»).
/// Requisiciones Aprobadas o con Compra parcial, líneas Pendientes, con fecha de entrega en el rango.
/// </summary>
public sealed class GetPedidosPendientesCompraQuery : IRequest<List<PedidoPendienteCompraResponse>>
{
    public string PlantaCode { get; set; } = default!;
    public DateTime? FechaEntregaDesde { get; set; }
    public DateTime? FechaEntregaHasta { get; set; }
    public string? FamiliaCode { get; set; }
    public string? SubFamiliaCode { get; set; }
    public string? ProveedorCode { get; set; }
    public string? CentroCostoCode { get; set; }
    public string? SubCentroCostoCode { get; set; }
}

public sealed class PedidoPendienteCompraResponse
{
    public string PlantaCode { get; set; } = default!;
    public string PedidoCode { get; set; } = default!;
    public int ItemNumber { get; set; }
    public DateTime FechaEntrega { get; set; }
    public string? Observaciones { get; set; }
    public string? OrdenTrabajoCode { get; set; }
    public string? TipoValeCode { get; set; }

    public string FamiliaCode { get; set; } = default!;
    public string FamiliaNombre { get; set; } = default!;
    public string SubFamiliaCode { get; set; } = default!;
    public string SubFamiliaNombre { get; set; } = default!;

    public string? ArticuloCode { get; set; }
    public string DescripcionArticulo { get; set; } = default!;
    public string UnidadMedidaCode { get; set; } = default!;
    public string? ProveedorCode { get; set; }
    public string? ProveedorNombre { get; set; }

    public decimal CantidadPedida { get; set; }
    /// <summary>Saldo por atender = Cantidad - CantidadEnCompra.</summary>
    public decimal Saldo { get; set; }
    public decimal PrecioPedido { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoUnitarioUsd { get; set; }
    public decimal Stock { get; set; }

    public string CentroCostoCode { get; set; } = default!;
    public string CentroCostoNombre { get; set; } = default!;
    public string SubCentroCostoCode { get; set; } = default!;
    public string SubCentroCostoNombre { get; set; } = default!;
}
