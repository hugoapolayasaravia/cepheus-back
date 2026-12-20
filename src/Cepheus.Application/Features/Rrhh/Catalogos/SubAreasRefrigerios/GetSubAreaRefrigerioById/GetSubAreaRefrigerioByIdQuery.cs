using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.GetSubAreaRefrigerioById
{
    public record GetSubAreaRefrigerioByIdQuery(int Id) : IRequest<SubAreaRefrigerioResponse>;
}
