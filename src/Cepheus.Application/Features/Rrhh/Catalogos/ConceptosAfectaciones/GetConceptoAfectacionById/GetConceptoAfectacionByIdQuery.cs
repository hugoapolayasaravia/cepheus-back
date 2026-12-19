using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.GetConceptoAfectacionById
{
    public record GetConceptoAfectacionByIdQuery(int Id) : IRequest<ConceptoAfectacionResponse>;
}
