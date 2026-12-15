using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.DeleteFleteTarifa
{
    public class DeleteFleteTarifaCommandHandler : IRequestHandler<DeleteFleteTarifaCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteFleteTarifaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(DeleteFleteTarifaCommand request, CancellationToken cancellationToken)
        {
            var tarifa = await _uow.Facturacion.Catalogos.FletesTarifa.Query()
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

            _uow.Facturacion.Catalogos.FletesTarifa.Remove(tarifa);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
