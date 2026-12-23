using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.GetCotizacionAccionesByCotizacion
{
    public record GetCotizacionAccionesByCotizacionQuery(string NegocioCode, string Year, string Month, string Code)
        : IRequest<List<CotizacionAccionResponse>>;
}
