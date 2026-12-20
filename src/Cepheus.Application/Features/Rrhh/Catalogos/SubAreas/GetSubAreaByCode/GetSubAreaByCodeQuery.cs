using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.GetSubAreaByCode
{
    public record GetSubAreaByCodeQuery(string Code) : IRequest<SubAreaResponse>;
}
