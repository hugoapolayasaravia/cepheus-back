using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.ToggleMotivoDiaStatus
{
    public class ToggleMotivoDiaStatusCommandHandler : IRequestHandler<ToggleMotivoDiaStatusCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public ToggleMotivoDiaStatusCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(ToggleMotivoDiaStatusCommand request, CancellationToken cancellationToken)
        {
            var entidad = await _uow.Rrhh.Catalogos.MotivosDia.Query()
                .FirstOrDefaultAsync(t => t.Code == request.Code, cancellationToken);

            if (entidad is null)
            {
                throw new KeyNotFoundException($"Motivo de día {request.Code} no encontrado.");
            }

            entidad.IsActive = !entidad.IsActive;
            await _uow.SaveChangesAsync(cancellationToken);
            return entidad.IsActive;
        }
    }
}
