using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.UpdateSubAreaRefrigerio
{
    public record UpdateSubAreaRefrigerioCommand(
        int Id,
        string SubAreaCode,
        string TipoTrabajadorCode,
        bool HasLunch,
        int LunchMinutes,
        bool HasDinner,
        int DinnerMinutes,
        byte[] RowVersion
    ) : IRequest<SubAreaRefrigerioResponse>;
}
