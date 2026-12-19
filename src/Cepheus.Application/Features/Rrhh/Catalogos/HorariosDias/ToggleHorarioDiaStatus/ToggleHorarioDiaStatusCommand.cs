using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.ToggleHorarioDiaStatus
{
    public record ToggleHorarioDiaStatusCommand(int Id) : IRequest<bool>;
}
