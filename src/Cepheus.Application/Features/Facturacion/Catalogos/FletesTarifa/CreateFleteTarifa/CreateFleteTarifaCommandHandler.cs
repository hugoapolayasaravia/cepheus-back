using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using Cepheus.Domain.Facturacion.Catalogos;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.CreateFleteTarifa
{
    public class CreateFleteTarifaCommandHandler : IRequestHandler<CreateFleteTarifaCommand, FleteTarifaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateFleteTarifaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FleteTarifaResponse> Handle(CreateFleteTarifaCommand request, CancellationToken cancellationToken)
        {
            var tarifa = new FleteTarifa
            {
                FleteCode = request.FleteCode.Trim().ToUpper(),
                PlantaCode = request.PlantaCode.Trim().ToUpper(),
                ProductoTipoCode = request.ProductoTipoCode.Trim(),
                ProductoCode = request.ProductoCode.Trim(),
                TransportistaCode = string.IsNullOrWhiteSpace(request.TransportistaCode)
                    ? FleteTarifa.TransportistaGeneral
                    : request.TransportistaCode.Trim(),
                Amount = request.Amount
            };

            await _uow.Facturacion.Catalogos.FletesTarifa.AddAsync(tarifa, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return FleteTarifaMapper.ToResponse(tarifa);
        }
    }
}
