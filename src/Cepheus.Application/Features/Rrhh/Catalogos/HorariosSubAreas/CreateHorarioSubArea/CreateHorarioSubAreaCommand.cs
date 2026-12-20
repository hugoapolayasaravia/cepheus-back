using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.CreateHorarioSubArea
{
    public record CreateHorarioSubAreaCommand(
        string SubAreaCode,
        string HorarioCode
    ) : IRequest<HorarioSubAreaResponse>;
}
