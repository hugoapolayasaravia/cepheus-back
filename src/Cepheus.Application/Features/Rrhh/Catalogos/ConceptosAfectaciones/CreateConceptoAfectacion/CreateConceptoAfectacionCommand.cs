using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.CreateConceptoAfectacion
{
    public record CreateConceptoAfectacionCommand(
        string ConceptoCode,
        string Side,
        string AfectoConceptoCode
    ) : IRequest<ConceptoAfectacionResponse>;
}
