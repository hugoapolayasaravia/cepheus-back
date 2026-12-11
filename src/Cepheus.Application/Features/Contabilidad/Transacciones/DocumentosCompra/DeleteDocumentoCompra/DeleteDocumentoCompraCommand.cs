using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DeleteDocumentoCompra
{
    /// <summary>Elimina un documento de compra con sus líneas (legacy: w_com_reg_documentos, Eliminar).</summary>
    public record DeleteDocumentoCompraCommand(
        string ComprobantePagoCode,
        string ProveedorCode,
        string NumeroDocumento) : IRequest<Unit>;
}
