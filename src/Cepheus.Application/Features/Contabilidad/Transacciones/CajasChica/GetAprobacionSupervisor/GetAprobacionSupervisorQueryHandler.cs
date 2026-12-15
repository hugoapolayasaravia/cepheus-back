using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.GetAprobacionSupervisor
{
    public class GetAprobacionSupervisorQueryHandler : IRequestHandler<GetAprobacionSupervisorQuery, AprobacionSupervisorResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _currentUser;

        public GetAprobacionSupervisorQueryHandler(IUnitOfWork uow, ICurrentUserService currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        public Task<AprobacionSupervisorResponse> Handle(GetAprobacionSupervisorQuery request, CancellationToken cancellationToken)
            => CajaChicaAprobacionSupervisor.ConsultarAsync(_uow, _currentUser, cancellationToken);
    }
}
