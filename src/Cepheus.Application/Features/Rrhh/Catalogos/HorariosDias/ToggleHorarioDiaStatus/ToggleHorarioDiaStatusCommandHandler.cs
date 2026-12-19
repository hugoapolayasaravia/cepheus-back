using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.ToggleHorarioDiaStatus
{
    public class ToggleHorarioDiaStatusCommandHandler : IRequestHandler<ToggleHorarioDiaStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleHorarioDiaStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleHorarioDiaStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.HorariosDias.Query()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Día de horario {request.Id} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
