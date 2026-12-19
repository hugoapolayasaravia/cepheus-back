using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.GetOrdenCompraAdmImpresion
{
    /// <summary>Datos completos para imprimir la OC de Administración (legacy: dw_rpt_ocompra / Logi_sp_Rpt_OCompra).</summary>
    public record GetOrdenCompraAdmImpresionQuery(string Code) : IRequest<OrdenCompraAdmImpresionResponse>;

    public class OrdenCompraAdmImpresionLinea
    {
        public int ItemNumber { get; set; }
        public string Glosa { get; set; } = default!;
        public string UnidadMedidaCode { get; set; } = default!;
        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
        /// <summary>Porcentaje.</summary>
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public string SubCentroCostoCode { get; set; } = default!;
    }

    public class OrdenCompraAdmImpresionResponse
    {
        public string Code { get; set; } = default!;
        public string Estado { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string ComprobantePagoCode { get; set; } = default!;
        public string ComprobantePagoName { get; set; } = default!;
        public bool AfectaIgv { get; set; }
        public bool AfectaRenta { get; set; }
        public bool AfectaFonavi { get; set; }
        public bool EsNoGravable { get; set; }
        public bool EsServicio { get; set; }
        public bool AfectaIgvExterior { get; set; }
        public string? EmitirDocumento { get; set; }
        public string ProveedorCode { get; set; } = default!;
        public string ProveedorName { get; set; } = default!;
        public string ProveedorDocumento { get; set; } = default!;
        public string? ProveedorContacto { get; set; }
        public string? ProveedorTelefono { get; set; }
        public string CompradorName { get; set; } = default!;
        public string MonedaCode { get; set; } = default!;
        public string? MonedaSimbolo { get; set; }
        public string LugarEnvioName { get; set; } = default!;
        public string? LugarEnvioDireccion { get; set; }
        public string FormaPagoName { get; set; } = default!;
        public string? NotaCompraName { get; set; }
        public string? Observaciones1 { get; set; }
        public string? Observaciones2 { get; set; }
        public string? AprobadoPor { get; set; }
        /// <summary>Nombre completo del aprobador (legacy: fn_nombreusuario(Usuario_Apro)); null si se aprobó sola por monto.</summary>
        public string? AprobadoPorNombre { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public decimal NetoCompra { get; set; }
        public decimal IgvCompra { get; set; }
        public decimal NoGravableCompra { get; set; }
        public decimal RentaCompra { get; set; }
        public decimal FonaviCompra { get; set; }
        public decimal ServicioCompra { get; set; }
        public decimal IgvExteriorCompra { get; set; }
        public decimal TotalCompra { get; set; }
        public List<OrdenCompraAdmImpresionLinea> Detalles { get; set; } = new();
    }
}
