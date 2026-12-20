using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.ToggleSubAreaHoraAl40Status
{
    public class ToggleSubAreaHoraAl40StatusCommandHandler : IRequestHandler<ToggleSubAreaHoraAl40StatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleSubAreaHoraAl40StatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleSubAreaHoraAl40StatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.SubAreasHorasAl40.Query()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Regla de horas al 40 % {request.Id} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
