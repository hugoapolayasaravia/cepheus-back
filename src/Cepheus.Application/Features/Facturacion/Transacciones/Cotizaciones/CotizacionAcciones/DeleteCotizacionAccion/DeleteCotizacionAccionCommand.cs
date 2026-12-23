using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.DeleteCotizacionAccion
{
    public record DeleteCotizacionAccionCommand(string NegocioCode, string Year, string Month, string Code, int Sequence)
        : IRequest;
}
