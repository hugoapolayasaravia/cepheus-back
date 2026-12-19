using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.UpdateRentaQuintaTramo
{
    public class UpdateRentaQuintaTramoCommandHandler : IRequestHandler<UpdateRentaQuintaTramoCommand, RentaQuintaTramoResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateRentaQuintaTramoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RentaQuintaTramoResponse> Handle(UpdateRentaQuintaTramoCommand request, CancellationToken cancellationToken)
        {
            var current = await _uow.Rrhh.Catalogos.RentaQuintaTramos.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (current is null)
            {
                throw new KeyNotFoundException($"Tramo de renta de 5ta {request.Id} no encontrado.");
            }

            var entidad = new RentaQuintaTramo
            {
                Id = request.Id,
                Year = request.Year,
                Sequence = request.Sequence,
                FromUit = request.FromUit,
                ToUit = request.ToUit,
                Rate = request.Rate,
                IsActive = current.IsActive,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Rrhh.Catalogos.RentaQuintaTramos.Update(entidad);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El registro fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await _uow.Rrhh.Catalogos.RentaQuintaTramos.Query()
                .AsNoTracking()
                .Where(t => t.Id == entidad.Id)
                .Select(RentaQuintaTramoProjection.Select)
                .FirstAsync(cancellationToken);
        }
    }
}
