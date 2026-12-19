using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.CreateTopeHorasOrdinarias
{
    public record CreateTopeHorasOrdinariasCommand(
        string Code,
        string Name,
        decimal Hours
    ) : IRequest<TopeHorasOrdinariasResponse>;
}
