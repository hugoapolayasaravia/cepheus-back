using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.GetGuiasTransporteDocumento
{
    /// <summary>Guías ya asignadas al documento (legacy dw_7: guías canceladas en el documento).</summary>
    public record GetGuiasTransporteDocumentoQuery(
        string ComprobantePagoCode,
        string ProveedorCode,
        string NumeroDocumento
    ) : IRequest<List<GuiaTransporteResponse>>;
}
