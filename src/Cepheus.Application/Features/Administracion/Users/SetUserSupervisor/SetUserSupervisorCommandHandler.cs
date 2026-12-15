using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Administracion.Users.Common;
using Cepheus.Application.Features.Administracion.Users.GetUserById;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Administracion.Users.SetUserSupervisor
{
    public class SetUserSupervisorCommandHandler : IRequestHandler<SetUserSupervisorCommand, UserResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ISender _sender;

        public SetUserSupervisorCommandHandler(IUnitOfWork uow, ISender sender)
        {
            _uow = uow;
            _sender = sender;
        }

        public async Task<UserResponse> Handle(SetUserSupervisorCommand request, CancellationToken cancellationToken)
        {
            var user = await _uow.Administracion.Users.Query()
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"Usuario {request.Id} no encontrado.");

            if (request.SupervisorId is { } supervisorId)
            {
                var supervisor = await _uow.Administracion.Users.Query()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == supervisorId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Supervisor {supervisorId} no encontrado.");

                if (!supervisor.IsActive)
                {
                    throw new InvalidOperationException("El supervisor se encuentra inactivo.");
                }
            }

            user.SupervisorId = request.SupervisorId;
            await _uow.SaveChangesAsync(cancellationToken);

            return await _sender.Send(new GetUserByIdQuery(request.Id), cancellationToken);
        }
    }
}
