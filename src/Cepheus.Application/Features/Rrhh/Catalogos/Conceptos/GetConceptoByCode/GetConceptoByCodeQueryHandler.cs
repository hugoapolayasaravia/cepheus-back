using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.GetConceptoByCode
{
    public class GetConceptoByCodeQueryHandler : IRequestHandler<GetConceptoByCodeQuery, ConceptoResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetConceptoByCodeQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoResponse> Handle(GetConceptoByCodeQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.Conceptos.Query()
                .AsNoTracking()
                .Where(t => t.Code == request.Code)
                .Select(ConceptoProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Concepto {request.Code} no encontrado.");
            }

            return resultado;
        }
    }
}
