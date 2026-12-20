using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.GetSubAreaHoraAl40ById
{
    public record GetSubAreaHoraAl40ByIdQuery(int Id) : IRequest<SubAreaHoraAl40Response>;
}
