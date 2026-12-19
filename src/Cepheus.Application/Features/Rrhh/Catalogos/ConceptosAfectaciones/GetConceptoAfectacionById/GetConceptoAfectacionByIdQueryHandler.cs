using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.GetConceptoAfectacionById
{
    public class GetConceptoAfectacionByIdQueryHandler : IRequestHandler<GetConceptoAfectacionByIdQuery, ConceptoAfectacionResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetConceptoAfectacionByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ConceptoAfectacionResponse> Handle(GetConceptoAfectacionByIdQuery request, CancellationToken cancellationToken)
        {
            var resultado = await _uow.Rrhh.Catalogos.ConceptosAfectaciones.Query()
                .AsNoTracking()
                .Where(t => t.Id == request.Id)
                .Select(ConceptoAfectacionProjection.Select)
                .FirstOrDefaultAsync(cancellationToken);

            if (resultado is null)
            {
                throw new KeyNotFoundException($"Afectación de concepto {request.Id} no encontrado.");
            }

            return resultado;
        }
    }
}
