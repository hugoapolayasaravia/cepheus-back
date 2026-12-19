using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.UpdateFormulaPlanilla
{
    public record UpdateFormulaPlanillaCommand(
        string Code,
        string FormulaType,
        string TipoTrabajadorCode,
        string Name,
        string Expression,
        int PeriodsValue,
        string? AccountCode,
        string? AnnexCode,
        byte[] RowVersion
    ) : IRequest<FormulaPlanillaResponse>;
}
