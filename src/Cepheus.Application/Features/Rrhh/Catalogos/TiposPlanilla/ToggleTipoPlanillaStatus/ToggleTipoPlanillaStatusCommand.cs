using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.ToggleTipoPlanillaStatus
{
    public record ToggleTipoPlanillaStatusCommand(string Code) : IRequest<bool>;
}
