namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.Common
{
    public class DocumentoAsientoMultipleResponse
    {
        public string ComprobantePagoCode { get; set; } = default!;
        public string NumeroDocumento { get; set; } = default!;
        public DateTime FechaEmision { get; set; }
        public string ProveedorCode { get; set; } = default!;
        public string? ProveedorRuc { get; set; }
        public string? ProveedorNombre { get; set; }
        public string MonedaCode { get; set; } = default!;
        public decimal TotalSol { get; set; }
    }

    public class AsientoMultipleResponse
    {
        public string AsientoCodigo { get; set; } = default!;
        public int Documentos { get; set; }
        public string Message { get; set; } = default!;
    }
}
