using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.UpdateSubArea
{
    public record UpdateSubAreaCommand(
        string Code,
        string Name,
        byte[] RowVersion
    ) : IRequest<SubAreaResponse>;
}
