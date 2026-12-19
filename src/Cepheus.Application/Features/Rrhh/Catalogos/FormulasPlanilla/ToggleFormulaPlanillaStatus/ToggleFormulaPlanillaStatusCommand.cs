using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.ToggleFormulaPlanillaStatus
{
    public record ToggleFormulaPlanillaStatusCommand(string Code) : IRequest<bool>;
}
