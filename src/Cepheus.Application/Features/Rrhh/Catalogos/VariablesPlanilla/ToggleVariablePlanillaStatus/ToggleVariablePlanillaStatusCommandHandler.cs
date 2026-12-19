using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.ToggleVariablePlanillaStatus
{
    public class ToggleVariablePlanillaStatusCommandHandler : IRequestHandler<ToggleVariablePlanillaStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleVariablePlanillaStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleVariablePlanillaStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.VariablesPlanilla.Query()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Variable de planilla {request.Code} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
