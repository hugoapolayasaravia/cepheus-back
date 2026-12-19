using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.ToggleControlFijoValorStatus
{
    public record ToggleControlFijoValorStatusCommand(int Id) : IRequest<bool>;
}
