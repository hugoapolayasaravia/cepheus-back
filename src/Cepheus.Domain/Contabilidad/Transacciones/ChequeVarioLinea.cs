using Cepheus.Domain.Contabilidad.Maestros;

namespace Cepheus.Domain.Contabilidad.Transacciones
{
    /// <summary>
    /// Línea de un Cheque Vario (legacy dbo.DCheVarios): cuenta contable específica (8 dígitos) que se carga al debe.
    ///
    ///   Item -> Item | Codigo_cta -> CuentaContableCode | Codigo_ane -> AnexoCode (solo si la cuenta tiene tipo de anexo)
    ///   descripcion_che -> Descripcion | fecha_che -> Fecha | montosol_che -> MontoSol
    ///   codigo_tdo -> ComprobantePagoCode ('00' = sin documento) | numero_doc -> NumeroDocumento
    ///   codigo_prv -> ProveedorCode | codigo_chi -> CajaChicaCode
    /// </summary>
    public class ChequeVarioLinea
    {
        public int Id { get; set; }

        public string ChequeCode { get; set; } = default!;
        public ChequeVario Cheque { get; set; } = default!;

        public int Item { get; set; }

        public string CuentaContableCode { get; set; } = default!;
        public CuentaContable CuentaContable { get; set; } = default!;

        public string? AnexoTipoCode { get; set; }
        public string? AnexoCode { get; set; }

        public string Descripcion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal MontoSol { get; set; }

        /// <summary>Legacy montodol_che.</summary>
        public decimal MontoDol { get; set; }

        /// <summary>Legacy tipcambio_tdo: tipo de cambio venta de la fecha de la línea (0 si no se registra).</summary>
        public decimal TipoCambio { get; set; }

        /// <summary>Legacy totdifsol_che: soles de la línea menos dólares × tipo de cambio del cheque (0 si el cheque es en soles).</summary>
        public decimal DiferenciaSol { get; set; }

        public string ComprobantePagoCode { get; set; } = "00";
        public string? NumeroDocumento { get; set; }
        public string? ProveedorCode { get; set; }
        public string? CajaChicaCode { get; set; }
    }
}
