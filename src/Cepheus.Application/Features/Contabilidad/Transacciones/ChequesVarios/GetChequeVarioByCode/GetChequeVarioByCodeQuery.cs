using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GetChequeVarioByCode
{
    public record GetChequeVarioByCodeQuery(string Code) : IRequest<ChequeVarioResponse>;

    public class GetChequeVarioByCodeQueryHandler : IRequestHandler<GetChequeVarioByCodeQuery, ChequeVarioResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetChequeVarioByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(GetChequeVarioByCodeQuery request, CancellationToken cancellationToken)
            => await ChequeVarioMapper.LoadAsync(_uow, request.Code.Trim(), cancellationToken)
               ?? throw new KeyNotFoundException($"Cheque {request.Code} no encontrado.");
    }
}
