using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.UpdateTipoPlanilla
{
    public record UpdateTipoPlanillaCommand(
        string Code,
        string Name,
        decimal HoursPerPeriod,
        int DaysPerPeriod,
        byte[] RowVersion
    ) : IRequest<TipoPlanillaResponse>;
}
