using Cepheus.Application.Features.Rrhh.Catalogos.Horarios.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Horarios.CreateHorario
{
    public record CreateHorarioCommand(
        string Name,
        string ScheduleType = "001",
        bool HasMeals = false,
        string? TopeHorasOrdinariasCode = null
    ) : IRequest<HorarioResponse>;
}