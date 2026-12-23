using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionMetradoDetalles.RepriceCotizacionMetrado
{
    /// <summary>«Actualizar precios» del metrado (ct_ActualizaPrecioscotizacionmetrado). Level = -1: todos los niveles.</summary>
    public record RepriceCotizacionMetradoCommand(string NegocioCode, string Year, string Month, string Code, int Level)
        : IRequest<int>;
}
