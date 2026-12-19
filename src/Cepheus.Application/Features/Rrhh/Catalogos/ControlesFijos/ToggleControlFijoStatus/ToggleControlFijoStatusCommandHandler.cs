using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.ToggleControlFijoStatus
{
    public class ToggleControlFijoStatusCommandHandler : IRequestHandler<ToggleControlFijoStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleControlFijoStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleControlFijoStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.ControlesFijos.Query()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Control fijo {request.Code} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
