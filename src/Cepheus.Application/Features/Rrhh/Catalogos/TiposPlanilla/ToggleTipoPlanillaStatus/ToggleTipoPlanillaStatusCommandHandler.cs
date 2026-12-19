using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.ToggleTipoPlanillaStatus
{
    public class ToggleTipoPlanillaStatusCommandHandler : IRequestHandler<ToggleTipoPlanillaStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleTipoPlanillaStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleTipoPlanillaStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.TiposPlanilla.Query()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Tipo de planilla {request.Code} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
