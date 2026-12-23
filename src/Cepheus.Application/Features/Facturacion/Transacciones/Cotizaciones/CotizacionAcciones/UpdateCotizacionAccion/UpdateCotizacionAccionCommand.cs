using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.UpdateCotizacionAccion
{
    public record UpdateCotizacionAccionCommand(
        string NegocioCode, string Year, string Month, string Code, int Sequence,
        string Description, EstadoAccionCotizacion Status, byte[] RowVersion
    ) : IRequest<CotizacionAccionResponse>;
}
