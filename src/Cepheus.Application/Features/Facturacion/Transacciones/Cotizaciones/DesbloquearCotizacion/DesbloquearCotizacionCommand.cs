using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.DesbloquearCotizacion
{
    /// <summary>Vuelve a permitir la edición de una cotización Pendiente bloqueada y aún no aprobada.</summary>
    public record DesbloquearCotizacionCommand(string NegocioCode, string Year, string Month, string Code) : IRequest<CotizacionResponse>;
}
