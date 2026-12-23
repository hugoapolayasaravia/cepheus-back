using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.CreateCotizacionAccion
{
    public record CreateCotizacionAccionCommand(
        string NegocioCode, string Year, string Month, string Code,
        string Description, EstadoAccionCotizacion? Status
    ) : IRequest<CotizacionAccionResponse>;
}
