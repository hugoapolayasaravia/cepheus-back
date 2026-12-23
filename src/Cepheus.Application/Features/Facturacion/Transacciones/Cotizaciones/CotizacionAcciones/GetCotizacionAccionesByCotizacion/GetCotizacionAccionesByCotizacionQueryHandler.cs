using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.GetCotizacionAccionesByCotizacion
{
    public class GetCotizacionAccionesByCotizacionQueryHandler
        : IRequestHandler<GetCotizacionAccionesByCotizacionQuery, List<CotizacionAccionResponse>>
    {
        private readonly IUnitOfWork _uow;

        public GetCotizacionAccionesByCotizacionQueryHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<CotizacionAccionResponse>> Handle(
            GetCotizacionAccionesByCotizacionQuery request, CancellationToken cancellationToken)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var items = await _uow.Facturacion.Transacciones.CotizacionesAcciones.Query()
                .AsNoTracking()
                .Where(a => a.NegocioCode == negocio && a.Year == request.Year
                         && a.Month == request.Month && a.Code == code)
                .OrderBy(a => a.Sequence)
                .ToListAsync(cancellationToken);

            return items.Select(CotizacionAccionResponse.Map).ToList();
        }
    }
}
