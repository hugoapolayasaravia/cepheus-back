using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.CreateTipoPlanilla
{
    public record CreateTipoPlanillaCommand(
        string Code,
        string Name,
        decimal HoursPerPeriod,
        int DaysPerPeriod
    ) : IRequest<TipoPlanillaResponse>;
}
