using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.CreateSemanaPlanilla
{
    public record CreateSemanaPlanillaCommand(
        int Year,
        string Code,
        DateTime StartDate,
        DateTime EndDate
    ) : IRequest<SemanaPlanillaResponse>;
}
