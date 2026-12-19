using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.UpdateTopeHorasOrdinarias
{
    public record UpdateTopeHorasOrdinariasCommand(
        string Code,
        string Name,
        decimal Hours,
        byte[] RowVersion
    ) : IRequest<TopeHorasOrdinariasResponse>;
}
