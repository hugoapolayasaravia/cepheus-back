using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.UpdateConceptoAfectacion
{
    public record UpdateConceptoAfectacionCommand(
        int Id,
        string ConceptoCode,
        string Side,
        string AfectoConceptoCode,
        byte[] RowVersion
    ) : IRequest<ConceptoAfectacionResponse>;
}
