using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.GetAfpTasaById
{
    public class GetAfpTasaByIdQueryHandler : IRequestHandler<GetAfpTasaByIdQuery, AfpTasaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetAfpTasaByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<AfpTasaResponse> Handle(GetAfpTasaByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.AfpTasas.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(AfpTasaProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Tasa de afp {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
