using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.ReferenciaCotizacion
{
    /// <summary>Botón «Ref.» de Pretensado: datos referenciales de la obra (visita). Con la cotización bloqueada. Envía el correo al área técnica.</summary>
    public record ReferenciaCotizacionCommand(
        string NegocioCode, string Year, string Month, string Code,
        string? Address, string? Contact, string? Phone, string? TecnicoCode, string? Note, DateTime? VisitDate
    ) : IRequest<CotizacionResponse>;
}
