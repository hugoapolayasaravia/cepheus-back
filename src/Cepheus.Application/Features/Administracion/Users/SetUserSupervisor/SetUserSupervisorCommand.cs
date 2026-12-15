using Cepheus.Application.Features.Administracion.Users.Common;
using MediatR;

namespace Cepheus.Application.Features.Administracion.Users.SetUserSupervisor
{
    /// <summary>Asigna (o quita, con null) el supervisor aprobador del usuario.</summary>
    public record SetUserSupervisorCommand(int Id, int? SupervisorId) : IRequest<UserResponse>;
}
