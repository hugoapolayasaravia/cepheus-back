using Cepheus.Domain.Comun;
using Cepheus.Domain.Facturacion.Maestros;

namespace Cepheus.Domain.Facturacion.Transacciones
{
    /// <summary>
    /// Factura de venta dentro de un lote de detracción (legacy DDetraccion). Está amarrada al comprobante de
    /// venta (TypeCode + DocumentNumber) y un comprobante solo puede estar en un lote.
    ///
    ///   Clave -> Line   Codigo_pla -> PlantCode   Codigo_cli -> ClienteCode   Ruc_doc -> Ruc
    ///   Numero_doc -> DocumentNumber (+ TypeCode "01")   Monto_doc -> Amount (detracción en soles)
    /// </summary>
    public class DetraccionVentaDocumento : IAuditableEntity
    {
        public string Year { get; set; } = default!;
        public string LotNumber { get; set; } = default!;
        public DetraccionVenta Detraccion { get; set; } = default!;

        public int Line { get; set; }

        public string PlantCode { get; set; } = default!;

        public string ClienteCode { get; set; } = default!;
        public Cliente Cliente { get; set; } = default!;

        public string Ruc { get; set; } = default!;

        public string TypeCode { get; set; } = default!;
        public string DocumentNumber { get; set; } = default!;
        public ComprobanteVenta Comprobante { get; set; } = default!;

        public decimal Amount { get; set; }

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
