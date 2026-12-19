using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.GetVariablePlanillaByCode
{
    public class GetVariablePlanillaByCodeQueryHandler : IRequestHandler<GetVariablePlanillaByCodeQuery, VariablePlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetVariablePlanillaByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<VariablePlanillaResponse> Handle(GetVariablePlanillaByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.VariablesPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(VariablePlanillaProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Variable de planilla {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
