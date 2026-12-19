using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.ToggleConceptoStatus
{
    public record ToggleConceptoStatusCommand(string Code) : IRequest<bool>;
}
