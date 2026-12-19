using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.ToggleTopeHorasOrdinariasStatus
{
    public class ToggleTopeHorasOrdinariasStatusCommandHandler : IRequestHandler<ToggleTopeHorasOrdinariasStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleTopeHorasOrdinariasStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleTopeHorasOrdinariasStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.TopesHorasOrdinarias.Query()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Tope de horas ordinarias {request.Code} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
