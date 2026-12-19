using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.ToggleVariablePlanillaStatus
{
    public record ToggleVariablePlanillaStatusCommand(string Code) : IRequest<bool>;
}
