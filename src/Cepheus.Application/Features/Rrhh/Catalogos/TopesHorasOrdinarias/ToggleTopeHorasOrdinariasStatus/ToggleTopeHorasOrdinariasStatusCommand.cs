using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.ToggleTopeHorasOrdinariasStatus
{
    public record ToggleTopeHorasOrdinariasStatusCommand(string Code) : IRequest<bool>;
}
