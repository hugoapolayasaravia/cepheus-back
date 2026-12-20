using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.CreateSubArea
{
    public record CreateSubAreaCommand(
        string Code,
        string Name
    ) : IRequest<SubAreaResponse>;
}
