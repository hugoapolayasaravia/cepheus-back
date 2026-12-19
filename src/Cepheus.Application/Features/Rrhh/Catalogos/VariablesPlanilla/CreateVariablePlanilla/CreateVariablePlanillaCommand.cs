using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.CreateVariablePlanilla
{
    public record CreateVariablePlanillaCommand(
        string Code,
        string Name,
        string Kind,
        decimal? Value,
        string? ConceptType,
        string? Definition,
        bool AvailableInPayroll,
        bool AvailableInCts,
        bool AvailableInGratification
    ) : IRequest<VariablePlanillaResponse>;
}
