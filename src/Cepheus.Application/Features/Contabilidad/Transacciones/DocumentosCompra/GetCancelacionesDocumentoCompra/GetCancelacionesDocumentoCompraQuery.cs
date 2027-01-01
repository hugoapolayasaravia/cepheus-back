using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetCancelacionesDocumentoCompra
{
    /// <summary>Pagos a proveedores que cancelan (total o parcialmente) un documento de compra: pestaña «Cancelación de Documento» del legacy.</summary>
    public record GetCancelacionesDocumentoCompraQuery(string ComprobantePagoCode, string ProveedorCode, string NumeroDocumento)
        : IRequest<List<CancelacionDocumentoCompraResponse>>;

    public class CancelacionDocumentoCompraResponse
    {
        /// <summary>Origen de la cancelación: "PAGO" (Pago a Proveedores) o "CHEQUEVARIO" (Mantenimiento de Cheques Varios).</summary>
        public string Origen { get; set; } = "PAGO";
        public string PagoCode { get; set; } = default!;
        public DateTime FechaEmision { get; set; }
        public string NumeroCheque { get; set; } = default!;
        public string? BancoName { get; set; }
        public string MonedaCode { get; set; } = default!;
        public decimal TotalSol { get; set; }
        public decimal PendienteSol { get; set; }
        public decimal PagoSol { get; set; }
        public decimal MontoRetenidoSol { get; set; }
        public bool Detraccion { get; set; }
        public string Estado { get; set; } = default!;
        public string? AsientoCancelacionCode { get; set; }
    }
}
