using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.ToggleFeriadoStatus
{
    public class ToggleFeriadoStatusCommandHandler : IRequestHandler<ToggleFeriadoStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleFeriadoStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleFeriadoStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.Feriados.Query()
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Feriado {request.Id} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
