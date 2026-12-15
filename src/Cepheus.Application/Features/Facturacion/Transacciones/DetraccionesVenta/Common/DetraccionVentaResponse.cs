namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common
{
    public class DetraccionVentaDocumentoResponse
    {
        public int Line { get; set; }
        public string PlantCode { get; set; } = default!;
        public string ClienteCode { get; set; } = default!;
        public string? ClienteName { get; set; }
        public string Ruc { get; set; } = default!;
        public string TypeCode { get; set; } = default!;
        public string DocumentNumber { get; set; } = default!;
        public DateTime IssueDate { get; set; }
        /// <summary>Total de la factura en soles.</summary>
        public decimal TotalSol { get; set; }
        /// <summary>Detracción del documento en soles (Monto_doc).</summary>
        public decimal Amount { get; set; }
        /// <summary>Documento del banco asignado a la factura (legacy documento_bco), vacío si aún no se crearon los correlativos.</summary>
        public string? DetractionDocument { get; set; }
    }

    public class DetraccionVentaResponse
    {
        public string Year { get; set; } = default!;
        public string LotNumber { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ProcessDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? Series1 { get; set; }
        public string? Series2 { get; set; }
        public decimal Percentage { get; set; }
        public int DocumentCount { get; set; }
        public decimal TotalSol { get; set; }
        public int StatusCode { get; set; }
        public string Status { get; set; } = default!;
        public string? CreatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
        public List<DetraccionVentaDocumentoResponse> Documents { get; set; } = new();
    }
}
