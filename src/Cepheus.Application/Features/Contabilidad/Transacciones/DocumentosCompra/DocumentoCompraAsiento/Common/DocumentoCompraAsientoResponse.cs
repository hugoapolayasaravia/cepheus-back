namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.Common
{
    public class DocumentoCompraAsientoResponse
    {
        public string ComprobantePagoCode { get; set; } = default!;
        public string ProveedorCode { get; set; } = default!;
        public string NumeroDocumento { get; set; } = default!;
        public string? AsientoCodigo { get; set; }
        public string Message { get; set; } = default!;
    }
}
