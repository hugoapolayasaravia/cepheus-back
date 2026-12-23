using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.CopyCotizacionNotasPlantilla
{
    /// <summary>
    /// Carga las notas de la cotización desde las plantillas activas del negocio
    /// (legacy ct_cotizacionNotas): reemplaza TODAS las notas actuales de la cotización.
    /// </summary>
    public record CopyCotizacionNotasPlantillaCommand(string NegocioCode, string Year, string Month, string Code)
        : IRequest<List<CotizacionNotaResponse>>;
}
