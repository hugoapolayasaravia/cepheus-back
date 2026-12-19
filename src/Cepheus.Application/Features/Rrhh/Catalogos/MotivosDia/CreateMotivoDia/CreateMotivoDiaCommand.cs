using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.CreateMotivoDia
{
    public record CreateMotivoDiaCommand(
        string Code,
        string Name,
        string Abbreviation
    ) : IRequest<MotivoDiaResponse>;
}
