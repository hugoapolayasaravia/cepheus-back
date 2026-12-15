using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetChequeMixtoByCode
{
    public record GetChequeMixtoByCodeQuery(string Code) : IRequest<ChequeMixtoResponse>;

    public class GetChequeMixtoByCodeQueryHandler : IRequestHandler<GetChequeMixtoByCodeQuery, ChequeMixtoResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetChequeMixtoByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeMixtoResponse> Handle(GetChequeMixtoByCodeQuery request, CancellationToken cancellationToken)
            => await ChequeMixtoMapper.LoadAsync(_uow, request.Code.Trim(), cancellationToken)
               ?? throw new KeyNotFoundException($"Cheque Clientes-Proveedores {request.Code} no encontrado.");
    }
}
