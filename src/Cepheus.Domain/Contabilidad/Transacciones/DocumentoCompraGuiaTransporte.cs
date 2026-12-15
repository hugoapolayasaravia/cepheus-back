using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Facturacion.Maestros;
using Cepheus.Domain.Facturacion.Transacciones;

namespace Cepheus.Domain.Contabilidad.Transacciones
{
    /// <summary>
    /// Guía de remisión de venta asignada a un documento de compra de un transportista
    /// (legacy: dbo.RComxTrans, ventana de Transportistas de w_com_reg_documentos).
    ///
    /// Una guía solo puede estar asignada a un documento (el legacy excluye de las pendientes las que ya están
    /// en RComxTrans), por eso GuiaNumber tiene índice único.
    ///
    /// Mapeo de columnas legacy -> propiedades:
    ///   codigo_tdo, numero_dco, codigo_prv -> ComprobantePagoCode, NumeroDocumento, ProveedorCode (FK DocumentoCompra)
    ///   numero_gve      -> GuiaNumber (FK GuiaRemisionVenta)
    ///   codigo_pla      -> PlantaCode
    ///   fecemision_gve  -> FechaEmisionGuia
    ///   fecemision_dco  -> FechaEmisionDocumento
    ///   codigo_tra      -> TransportistaCode
    ///   fecproceso      -> cubierto por CreatedAt (auditoría)
    /// </summary>
    public class DocumentoCompraGuiaTransporte : IAuditableEntity
    {
        public string ComprobantePagoCode { get; set; } = default!;
        public string NumeroDocumento { get; set; } = default!;
        public string ProveedorCode { get; set; } = default!;
        public DocumentoCompra DocumentoCompra { get; set; } = default!;

        public string GuiaNumber { get; set; } = default!;
        public GuiaRemisionVenta Guia { get; set; } = default!;

        public string PlantaCode { get; set; } = default!;
        public Planta Planta { get; set; } = default!;

        public DateTime FechaEmisionGuia { get; set; }
        public DateTime FechaEmisionDocumento { get; set; }

        public string TransportistaCode { get; set; } = default!;
        public TransportistaVenta Transportista { get; set; } = default!;

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
