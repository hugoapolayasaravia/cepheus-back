using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.UpdateHorarioSubArea
{
    public record UpdateHorarioSubAreaCommand(
        int Id,
        string SubAreaCode,
        string HorarioCode,
        byte[] RowVersion
    ) : IRequest<HorarioSubAreaResponse>;
}
