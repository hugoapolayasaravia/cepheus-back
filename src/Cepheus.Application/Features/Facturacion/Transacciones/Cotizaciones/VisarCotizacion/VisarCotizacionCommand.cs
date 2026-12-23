using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.VisarCotizacion
{
    /// <summary>Visado del área de ventas: Indicator A = Aprobado, O = Observado, R = Rechazado.</summary>
    public record VisarCotizacionCommand(
        string NegocioCode, string Year, string Month, string Code, string Indicator, string? Note
    ) : IRequest<CotizacionResponse>;
}
