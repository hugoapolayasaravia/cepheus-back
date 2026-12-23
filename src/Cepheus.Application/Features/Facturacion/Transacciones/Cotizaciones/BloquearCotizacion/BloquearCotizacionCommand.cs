using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.BloquearCotizacion
{
    /// <summary>Termina la edición: la cotización queda no modificable y se avisa para su visto bueno.</summary>
    public record BloquearCotizacionCommand(string NegocioCode, string Year, string Month, string Code) : IRequest<CotizacionResponse>;
}
