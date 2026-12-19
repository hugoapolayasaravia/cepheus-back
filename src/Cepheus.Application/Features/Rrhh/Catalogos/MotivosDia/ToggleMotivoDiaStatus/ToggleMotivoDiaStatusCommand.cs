using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.ToggleMotivoDiaStatus
{
    public record ToggleMotivoDiaStatusCommand(string Code) : IRequest<bool>;
}
