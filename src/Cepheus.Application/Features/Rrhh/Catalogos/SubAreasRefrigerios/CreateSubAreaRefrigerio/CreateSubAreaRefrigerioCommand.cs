using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.CreateSubAreaRefrigerio
{
    public record CreateSubAreaRefrigerioCommand(
        string SubAreaCode,
        string TipoTrabajadorCode,
        bool HasLunch,
        int LunchMinutes,
        bool HasDinner,
        int DinnerMinutes
    ) : IRequest<SubAreaRefrigerioResponse>;
}
