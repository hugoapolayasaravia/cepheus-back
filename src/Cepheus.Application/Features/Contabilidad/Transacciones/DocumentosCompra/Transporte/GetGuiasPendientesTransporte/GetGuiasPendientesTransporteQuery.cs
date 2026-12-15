using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.GetGuiasPendientesTransporte
{
    /// <summary>Guías de transportistas del proveedor aún no asignadas a ningún documento (legacy com_guiasxtransportistas).</summary>
    public record GetGuiasPendientesTransporteQuery(
        string ComprobantePagoCode,
        string ProveedorCode,
        string NumeroDocumento,
        DateTime? Desde,
        DateTime? Hasta
    ) : IRequest<List<GuiaTransporteResponse>>;
}
