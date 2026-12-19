using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.UpdateRentaQuintaParametro
{
    public class UpdateRentaQuintaParametroCommandHandler : IRequestHandler<UpdateRentaQuintaParametroCommand, RentaQuintaParametroResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateRentaQuintaParametroCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RentaQuintaParametroResponse> Handle(UpdateRentaQuintaParametroCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.RentaQuintaParametros.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Parámetro de renta de 5ta {request.Id} no encontrado.");
            }

            var entidad = new RentaQuintaParametro
            {
                Id = request.Id,
                Year = request.Year,
                TipoPlanillaCode = request.TipoPlanillaCode.Trim(),
                UitAmount = request.UitAmount,
                PeriodsPerYear = request.PeriodsPerYear,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.RentaQuintaParametros.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.RentaQuintaParametros.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(RentaQuintaParametroProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
