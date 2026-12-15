using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GetDetraccionVenta
{
    public class GetDetraccionVentaQueryHandler : IRequestHandler<GetDetraccionVentaQuery, DetraccionVentaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetDetraccionVentaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DetraccionVentaResponse> Handle(GetDetraccionVentaQuery request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            return await DetraccionVentaMapper.LoadAsync(_uow, year, lot, cancellationToken)
                ?? throw new KeyNotFoundException(DetraccionVentaRules.NotFoundMessage(year, lot));
        }
    }
}
