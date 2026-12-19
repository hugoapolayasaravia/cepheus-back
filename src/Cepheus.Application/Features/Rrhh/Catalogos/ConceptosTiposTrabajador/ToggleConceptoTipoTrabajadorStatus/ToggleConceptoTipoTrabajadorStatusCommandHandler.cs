using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.ToggleConceptoTipoTrabajadorStatus
{
    public class ToggleConceptoTipoTrabajadorStatusCommandHandler : IRequestHandler<ToggleConceptoTipoTrabajadorStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleConceptoTipoTrabajadorStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleConceptoTipoTrabajadorStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Concepto por tipo de trabajador {request.Id} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
