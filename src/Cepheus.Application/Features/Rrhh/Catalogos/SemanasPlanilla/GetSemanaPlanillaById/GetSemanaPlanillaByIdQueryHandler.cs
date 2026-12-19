using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.GetSemanaPlanillaById
{
    public class GetSemanaPlanillaByIdQueryHandler : IRequestHandler<GetSemanaPlanillaByIdQuery, SemanaPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetSemanaPlanillaByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SemanaPlanillaResponse> Handle(GetSemanaPlanillaByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.SemanasPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(SemanaPlanillaProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Semana de planilla {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
