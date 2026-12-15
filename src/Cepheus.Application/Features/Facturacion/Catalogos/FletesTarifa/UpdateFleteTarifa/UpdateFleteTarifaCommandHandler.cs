using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using Cepheus.Domain.Facturacion.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.UpdateFleteTarifa
{
    public class UpdateFleteTarifaCommandHandler : IRequestHandler<UpdateFleteTarifaCommand, FleteTarifaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateFleteTarifaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FleteTarifaResponse> Handle(UpdateFleteTarifaCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Facturacion.Catalogos.FletesTarifa.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t =>
                    t.FleteCode == request.FleteCode &&
                    t.PlantaCode == request.PlantaCode &&
                    t.ProductoTipoCode == request.ProductoTipoCode &&
                    t.ProductoCode == request.ProductoCode &&
                    t.TransportistaCode == request.TransportistaCode, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException("Tarifa de flete no encontrada para la combinación indicada.");
            }

            var tarifa = new FleteTarifa
            {
                FleteCode = request.FleteCode,
                PlantaCode = request.PlantaCode,
                ProductoTipoCode = request.ProductoTipoCode,
                ProductoCode = request.ProductoCode,
                TransportistaCode = request.TransportistaCode,
                Amount = request.Amount,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Facturacion.Catalogos.FletesTarifa.Update(tarifa);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "La tarifa fue modificada por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return FleteTarifaMapper.ToResponse(tarifa);
        }
    }
}
