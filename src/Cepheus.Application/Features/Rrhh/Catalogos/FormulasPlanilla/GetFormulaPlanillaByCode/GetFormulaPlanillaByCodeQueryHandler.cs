using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.GetFormulaPlanillaByCode
{
    public class GetFormulaPlanillaByCodeQueryHandler : IRequestHandler<GetFormulaPlanillaByCodeQuery, FormulaPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetFormulaPlanillaByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<FormulaPlanillaResponse> Handle(GetFormulaPlanillaByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.FormulasPlanilla.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(FormulaPlanillaProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Fórmula de planilla {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
