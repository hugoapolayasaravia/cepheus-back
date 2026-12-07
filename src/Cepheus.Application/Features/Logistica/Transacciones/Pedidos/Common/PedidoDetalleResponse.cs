// Cepheus.Application/Features/Logistica/Transacciones/Pedidos/Common/PedidoDetalleResponse.cs
namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.Common
{
    public class PedidoDetalleResponse
    {
        public string PlantaCode { get; set; } = default!;
        public string PedidoCode { get; set; } = default!;
        public int ItemNumber { get; set; }

        public string? ArticuloCode { get; set; }
        public string DescripcionArticulo { get; set; } = default!;

        public string UnidadMedidaCode { get; set; } = default!;
        public decimal PrecioArticulo { get; set; }
        public decimal CantidadArticulo { get; set; }
        public decimal TotalArticulo { get; set; }

        public string EstadoPedidoDetalle { get; set; } = default!;

        public string? OrdenCompraCode { get; set; }
        public string? ProveedorCode { get; set; }

        /// <summary>Cantidad ya tomada por cotizaciones (informativa).</summary>
        public decimal CantidadCotizada { get; set; }

        /// <summary>Cantidad ya tomada por órdenes de compra. Saldo por comprar = CantidadArticulo - CantidadEnCompra.</summary>
        public decimal CantidadEnCompra { get; set; }

        /// <summary>
        /// Cantidad ya recibida por notas de ingreso de las órdenes de compra que atienden esta línea (lo entregado en los
        /// orígenes de OC no anuladas). Pendiente de entrega = CantidadArticulo - CantidadEntregada.
        /// </summary>
        public decimal CantidadEntregada { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}