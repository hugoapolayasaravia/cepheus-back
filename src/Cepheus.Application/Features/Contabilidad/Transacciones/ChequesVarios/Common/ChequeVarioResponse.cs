using Cepheus.Domain.Contabilidad.Enum;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common
{
    public class ChequeVarioResponse
    {
        public string Code { get; set; } = default!;
        public string NumeroCheque { get; set; } = default!;
        public string NumeroControl { get; set; } = default!;
        public string BancoCode { get; set; } = default!;
        public string BancoName { get; set; } = default!;
        public string CuentaBancariaNumero { get; set; } = default!;
        public string CuentaContableCode { get; set; } = default!;
        public DateTime FechaEmision { get; set; }
        public string PlantaCode { get; set; } = default!;
        public string PagarA { get; set; } = default!;
        public string Glosa { get; set; } = default!;
        public decimal TotalSol { get; set; }
        public string? AsientoCancelacionCode { get; set; }
        public string? AsientoAnulacionCode { get; set; }
        public EstadoPagoProveedor Estado { get; set; }
        public DateTime? FechaAnulacion { get; set; }
        public bool ComprobanteCajaBancosImpreso { get; set; }
        public List<ChequeVarioLineaResponse> Lineas { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }

    public class ChequeVarioLineaResponse
    {
        public int Item { get; set; }
        public string CuentaContableCode { get; set; } = default!;
        public string CuentaContableName { get; set; } = default!;
        public string? AnexoTipoCode { get; set; }
        public string? AnexoCode { get; set; }
        public string? AnexoName { get; set; }
        public string Descripcion { get; set; } = default!;
        public DateTime Fecha { get; set; }
        public decimal MontoSol { get; set; }
        public string ComprobantePagoCode { get; set; } = default!;
        public string? NumeroDocumento { get; set; }
        public string? ProveedorCode { get; set; }
        public string? CajaChicaCode { get; set; }
    }

    public class ChequeVarioListItemResponse
    {
        public string Code { get; set; } = default!;
        public DateTime FechaEmision { get; set; }
        public string NumeroCheque { get; set; } = default!;
        public string BancoCode { get; set; } = default!;
        public string BancoName { get; set; } = default!;
        public string PagarA { get; set; } = default!;
        public string Glosa { get; set; } = default!;
        public EstadoPagoProveedor Estado { get; set; }
        public bool ComprobanteCajaBancosImpreso { get; set; }
        public string? AsientoCancelacionCode { get; set; }
        public decimal TotalSol { get; set; }
    }
}
