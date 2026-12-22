using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.GetDocumentoCompraImpresion
{
    /// <summary>Datos para imprimir el documento de compra (misma maqueta que la OC de Administración).</summary>
    public record GetDocumentoCompraImpresionQuery(string ComprobantePagoCode, string ProveedorCode, string NumeroDocumento)
        : IRequest<DocumentoCompraImpresionResponse>;

    public class DocumentoCompraImpresionLinea
    {
        public int ItemNumber { get; set; }
        public string PlantaCode { get; set; } = default!;
        public string CuentaContableCode { get; set; } = default!;
        public string? CuentaContableName { get; set; }
        public string? AnexoCode { get; set; }
        public string Detalle { get; set; } = default!;
        public string UnidadMedidaCode { get; set; } = default!;
        public decimal Cantidad { get; set; }
        public decimal PrecioSol { get; set; }
        public decimal ParcialSol { get; set; }
    }

    public class DocumentoCompraImpresionResponse
    {
        public string ComprobantePagoCode { get; set; } = default!;
        public string ComprobantePagoName { get; set; } = default!;
        public string NumeroDocumento { get; set; } = default!;
        public string ProveedorCode { get; set; } = default!;
        public string ProveedorName { get; set; } = default!;
        public string ProveedorDocumento { get; set; } = default!;
        public DateTime FechaEmision { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string FormaPagoName { get; set; } = default!;
        public string MonedaCode { get; set; } = default!;
        public string? MonedaSimbolo { get; set; }
        public decimal? TipoCambioVenta { get; set; }
        public string Glosa { get; set; } = default!;
        public string Estado { get; set; } = default!;
        public string? AsientoProvisionCode { get; set; }
        public string? OrdenCode { get; set; }
        public string? Procedencia { get; set; }
        public string? DocumentoOrigen { get; set; }
        public bool AfectaIgv { get; set; }
        public bool AfectaRenta { get; set; }
        public bool AfectaFonavi { get; set; }
        public bool EsNoGravable { get; set; }
        public bool EsServicio { get; set; }
        public bool AfectaIgvExterior { get; set; }
        public decimal ParcialSol { get; set; }
        public decimal IgvSol { get; set; }
        public decimal NoGravableSol { get; set; }
        public decimal RentaSol { get; set; }
        public decimal FonaviSol { get; set; }
        public decimal ServicioSol { get; set; }
        public decimal IgvExteriorSol { get; set; }
        public decimal TotalSol { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<DocumentoCompraImpresionLinea> Detalles { get; set; } = new();
    }
}
