using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.CreateSubAreaHoraAl40
{
    public record CreateSubAreaHoraAl40Command(
        string SubAreaCode,
        string StartTime,
        string? EndTime
    ) : IRequest<SubAreaHoraAl40Response>;
}
