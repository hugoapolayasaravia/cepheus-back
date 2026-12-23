using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.CopiarCotizacion
{
    /// <summary>Recotizar (guarda referencia a la original) o Copiar (sin referencia). Mode: "Recotizacion" | "Copia".</summary>
    public record CopiarCotizacionCommand(string NegocioCode, string Year, string Month, string Code, string Mode) : IRequest<CotizacionResponse>;
}
