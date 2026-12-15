using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.GetFleteTarifa
{
    public class GetFleteTarifaQueryHandler : IRequestHandler<GetFleteTarifaQuery, FleteTarifaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetFleteTarifaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FleteTarifaResponse> Handle(GetFleteTarifaQuery request, CancellationToken cancellationToken)
        {
            var tarifa = await _uow.Facturacion.Catalogos.FletesTarifa.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t =>
                    t.FleteCode == request.FleteCode &&
                    t.PlantaCode == request.PlantaCode &&
                    t.ProductoTipoCode == request.ProductoTipoCode &&
                    t.ProductoCode == request.ProductoCode &&
                    t.TransportistaCode == request.TransportistaCode, cancellationToken);

            if (tarifa is null)
            {
                throw new KeyNotFoundException("Tarifa de flete no encontrada para la combinación indicada.");
            }

            return FleteTarifaMapper.ToResponse(tarifa);
        }
    }
}
