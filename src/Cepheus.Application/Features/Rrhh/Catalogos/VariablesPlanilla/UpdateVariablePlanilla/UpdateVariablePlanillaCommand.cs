using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.UpdateVariablePlanilla
{
    public record UpdateVariablePlanillaCommand(
        string Code,
        string Name,
        string Kind,
        decimal? Value,
        string? ConceptType,
        string? Definition,
        bool AvailableInPayroll,
        bool AvailableInCts,
        bool AvailableInGratification,
        byte[] RowVersion
    ) : IRequest<VariablePlanillaResponse>;
}
