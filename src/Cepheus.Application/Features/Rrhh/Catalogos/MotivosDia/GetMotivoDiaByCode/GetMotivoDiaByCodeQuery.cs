using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.GetMotivoDiaByCode
{
    public record GetMotivoDiaByCodeQuery(string Code) : IRequest<MotivoDiaResponse>;
}
