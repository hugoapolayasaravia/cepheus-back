using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.ToggleSemanaPlanillaStatus
{
    public record ToggleSemanaPlanillaStatusCommand(int Id) : IRequest<bool>;
}
