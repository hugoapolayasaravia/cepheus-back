using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ObservaCotizacion
{
    /// <summary>
    /// «Observa» de Pretensado (3 etapas secuenciales): 1 Paraliza, 2 Absuelta, 3 Reanuda. La etapa que se registra es la primera
    /// sin completar. Con Reiniciar = true (solo cuando las 3 están completas) se borran las 9 columnas y vuelve a empezar.
    /// </summary>
    public record ObservaCotizacionCommand(string NegocioCode, string Year, string Month, string Code, string? Note, bool Reiniciar) : IRequest<CotizacionResponse>;
}
