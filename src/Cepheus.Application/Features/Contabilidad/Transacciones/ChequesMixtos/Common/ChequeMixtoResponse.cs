using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common
{
    /// <summary>Cheque Clientes-Proveedores: la operación (documentos de compra incluidos) y los documentos de venta que cancela.</summary>
    public class ChequeMixtoResponse
    {
        public PagoProveedorResponse Cheque { get; set; } = default!;
        public List<ChequeMixtoVentaResponse> DocumentosVenta { get; set; } = new();
    }

    public class ChequeMixtoVentaResponse
    {
        public string ComprobantePagoCode { get; set; } = default!;
        public string NumeroDocumento { get; set; } = default!;
        public DateTime FechaEmision { get; set; }

        /// <summary>Total del documento con el signo del legacy (factura, boleta y nota de débito negativos; nota de crédito positiva).</summary>
        public decimal TotalSol { get; set; }
        public decimal PendienteSol { get; set; }

        /// <summary>Lo aplicado al documento (nunca mayor al pendiente).</summary>
        public decimal PagoSol { get; set; }

        /// <summary>Monto real que se ingresó; puede superar al pendiente (el exceso es la diferencia).</summary>
        public decimal PagoRealSol { get; set; }
        public decimal DiferenciaSol { get; set; }
        public string? AsientoProvisionCode { get; set; }
    }
}
