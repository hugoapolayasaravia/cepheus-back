using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.UpdateSubAreaHoraAl40
{
    public record UpdateSubAreaHoraAl40Command(
        int Id,
        string SubAreaCode,
        string StartTime,
        string? EndTime,
        byte[] RowVersion
    ) : IRequest<SubAreaHoraAl40Response>;
}
