using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.ToggleConceptoAfectacionStatus
{
    public record ToggleConceptoAfectacionStatusCommand(int Id) : IRequest<bool>;
}
