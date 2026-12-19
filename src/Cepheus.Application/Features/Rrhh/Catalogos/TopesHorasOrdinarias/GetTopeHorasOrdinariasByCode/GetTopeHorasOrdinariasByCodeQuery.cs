using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.GetTopeHorasOrdinariasByCode
{
    public record GetTopeHorasOrdinariasByCodeQuery(string Code) : IRequest<TopeHorasOrdinariasResponse>;
}
