using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.UpdateSemanaPlanilla
{
    public record UpdateSemanaPlanillaCommand(
        int Id,
        int Year,
        string Code,
        DateTime StartDate,
        DateTime EndDate,
        byte[] RowVersion
    ) : IRequest<SemanaPlanillaResponse>;
}
