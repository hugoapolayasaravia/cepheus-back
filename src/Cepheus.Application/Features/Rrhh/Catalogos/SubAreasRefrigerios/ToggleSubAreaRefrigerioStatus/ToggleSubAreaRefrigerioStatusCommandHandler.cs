using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.ToggleSubAreaRefrigerioStatus
{
    public class ToggleSubAreaRefrigerioStatusCommandHandler : IRequestHandler<ToggleSubAreaRefrigerioStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleSubAreaRefrigerioStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleSubAreaRefrigerioStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.SubAreasRefrigerios.Query()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Refrigerio por subárea {request.Id} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
