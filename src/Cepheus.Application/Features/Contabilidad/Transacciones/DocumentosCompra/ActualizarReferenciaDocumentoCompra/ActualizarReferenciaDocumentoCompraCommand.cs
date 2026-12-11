using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarReferenciaDocumentoCompra
{
    /// <summary>
    /// «M.Referencia» del legacy (ue_set_btn_mod_ref): en una nota de débito (08) solo se corrige el documento al que
    /// hace referencia, aunque ya tenga asiento. Los demás datos del documento no se tocan.
    /// </summary>
    public record ActualizarReferenciaDocumentoCompraCommand(
        string ComprobantePagoCode, string ProveedorCode, string NumeroDocumento,
        string DocumentoOrigenComprobantePagoCode, string DocumentoOrigenNumero) : IRequest<Unit>;
}
