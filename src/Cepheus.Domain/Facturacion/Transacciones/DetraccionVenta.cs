using Cepheus.Domain.Comun;
using Cepheus.Domain.Facturacion.Enum;

namespace Cepheus.Domain.Facturacion.Transacciones
{
    /// <summary>
    /// Lote de detracción de venta: facturas de venta sujetas a detracción que se depositan en bloque
    /// (legacy w_reg_detraccion, tabla RDetraccion). Clave: Year + LotNumber.
    ///
    ///   AnoProceso_lot   -> Year            Codigo_lot     -> LotNumber (correlativo por año)
    ///   FecInicial_lot / FecFinal_lot -> StartDate / EndDate (rango de emisión de las facturas)
    ///   FecProceso_lot   -> ProcessDate     FecPago_lot    -> PaymentDate (fecha del depósito, al crear correlativos)
    ///   NumSerie1_lot / NumSerie2_lot -> Series1 / Series2 (series de factura a incluir)
    ///   CanDocumentos_lot -> DocumentCount  Total_lot      -> TotalSol (suma de las detracciones)
    ///   Estado_lot       -> Status
    ///   (el 12% era fijo en la ventana, wimp = 12)  -> Percentage (se guarda con el lote)
    /// </summary>
    public class DetraccionVenta : IAuditableEntity
    {
        public string Year { get; set; } = default!;
        public string LotNumber { get; set; } = default!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ProcessDate { get; set; }

        public string? Series1 { get; set; }
        public string? Series2 { get; set; }

        public decimal Percentage { get; set; } = 12m;

        public int DocumentCount { get; set; }
        public decimal TotalSol { get; set; }

        public EstadoDetraccionVenta Status { get; set; } = EstadoDetraccionVenta.Pendiente;

        public DateTime? PaymentDate { get; set; }

        public ICollection<DetraccionVentaDocumento> Documents { get; set; } = new List<DetraccionVentaDocumento>();

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
