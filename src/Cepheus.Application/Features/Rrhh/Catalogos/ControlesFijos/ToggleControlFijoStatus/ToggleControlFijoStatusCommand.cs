using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.ToggleControlFijoStatus
{
    public record ToggleControlFijoStatusCommand(string Code) : IRequest<bool>;
}
