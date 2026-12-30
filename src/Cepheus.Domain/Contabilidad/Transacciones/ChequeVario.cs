using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Contabilidad.Catalogos;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Maestros;

namespace Cepheus.Domain.Contabilidad.Transacciones
{
    /// <summary>
    /// Cheque Vario (legacy w_com_reg_cheques_varios): cheque / transferencia que carga cuentas contables libres
    /// (no documentos de compra) y se abona a la cuenta contable del banco. Cabecera.
    ///
    /// Legacy: dbo.RCheCompras con tipo_che = '4' y Codigo_prv = '' (sin proveedor), detalle en dbo.DCheVarios.
    /// Puede ser en soles o dólares (RCheCompras.Moneda_che / tipcambio_che / TotalDol_che): en dólares el total en soles
    /// es round(Σ dólares × tipo de cambio del cheque, 2) y la diferencia contra las líneas va a diferencia de cambio.
    ///
    ///   Codigo_che -> Code | NumCheque_che -> NumeroCheque | NroControl_che -> NumeroControl
    ///   Codigo_ban + numero_cta -> BancoCode + CuentaBancariaNumero | FecEmision_che -> FechaEmision
    ///   TotalSol_che (= PagoSol_che) -> TotalSol (suma de las líneas, SP ad_act_cheques_varios)
    ///   AsiCancelacion_che -> AsientoCancelacionCode | Estado_che -> Estado | impresion_che -> ComprobanteCajaBancosImpreso
    ///   pagarprv_che -> PagarA | glosa_che -> Glosa | codigo_pla -> PlantaCode | codigo_cta -> CuentaContableCode
    /// </summary>
    public class ChequeVario : IAuditableEntity
    {
        public string Code { get; set; } = default!;

        public string NumeroCheque { get; set; } = string.Empty;
        public string NumeroControl { get; set; } = "*";

        public string BancoCode { get; set; } = default!;
        public Banco Banco { get; set; } = default!;

        public string CuentaBancariaNumero { get; set; } = default!;
        public CuentaBancaria CuentaBancaria { get; set; } = default!;

        public string CuentaContableCode { get; set; } = default!;
        public CuentaContable CuentaContable { get; set; } = default!;

        public DateTime FechaEmision { get; set; }

        public string PlantaCode { get; set; } = default!;
        public Planta Planta { get; set; } = default!;

        public string PagarA { get; set; } = string.Empty;
        public string Glosa { get; set; } = string.Empty;

        /// <summary>Moneda del cheque: PEN o USD (debe coincidir con la moneda de la cuenta bancaria).</summary>
        public string MonedaCode { get; set; } = "PEN";

        /// <summary>Tipo de cambio venta de la fecha de emisión (1 si es soles).</summary>
        public decimal TipoCambio { get; set; } = 1m;

        public decimal TotalSol { get; set; }
        public decimal TotalDol { get; set; }

        public string? AsientoCancelacionCode { get; set; }
        public string? AsientoAnulacionCode { get; set; }

        public EstadoPagoProveedor Estado { get; set; } = EstadoPagoProveedor.Pendiente;
        public DateTime? FechaAnulacion { get; set; }
        public bool ComprobanteCajaBancosImpreso { get; set; }

        public ICollection<ChequeVarioLinea> Lineas { get; set; } = new List<ChequeVarioLinea>();

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public byte[] RowVersion { get; set; } = default!;
    }
}
