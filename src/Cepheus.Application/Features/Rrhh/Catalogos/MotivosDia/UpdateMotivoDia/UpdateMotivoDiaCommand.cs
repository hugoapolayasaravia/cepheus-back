using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.UpdateMotivoDia
{
    public record UpdateMotivoDiaCommand(
        string Code,
        string Name,
        string Abbreviation,
        byte[] RowVersion
    ) : IRequest<MotivoDiaResponse>;
}
