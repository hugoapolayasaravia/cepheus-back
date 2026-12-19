using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.CreateHorarioDia
{
    public record CreateHorarioDiaCommand(
        string HorarioCode,
        int WeekDay,
        bool IsRestDay,
        string? EntryTime,
        string? ExitTime,
        string? LunchStart,
        string? LunchEnd,
        string? DinnerStart,
        string? DinnerEnd,
        int ToleranceMinutes
    ) : IRequest<HorarioDiaResponse>;
}
