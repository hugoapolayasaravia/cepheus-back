using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.ToggleRentaQuintaTramoStatus
{
    public class ToggleRentaQuintaTramoStatusCommandHandler : IRequestHandler<ToggleRentaQuintaTramoStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleRentaQuintaTramoStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleRentaQuintaTramoStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.RentaQuintaTramos.Query()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Tramo de renta de 5ta {request.Id} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
