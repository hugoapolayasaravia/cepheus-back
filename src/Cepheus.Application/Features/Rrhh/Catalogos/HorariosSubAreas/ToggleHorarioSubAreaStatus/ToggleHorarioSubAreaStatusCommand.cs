using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.ToggleHorarioSubAreaStatus
{
    public record ToggleHorarioSubAreaStatusCommand(int Id) : IRequest<bool>;
}
