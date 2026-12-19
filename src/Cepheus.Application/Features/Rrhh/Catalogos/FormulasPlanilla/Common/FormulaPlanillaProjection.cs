using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common
{
    internal static class FormulaPlanillaProjection
    {
        public static readonly Expression<Func<FormulaPlanilla, FormulaPlanillaResponse>> Select = t => new FormulaPlanillaResponse
        {
            Code = t.Code,
            FormulaType = t.FormulaType,
            TipoTrabajadorCode = t.TipoTrabajadorCode,
            TipoTrabajadorName = t.TipoTrabajador.Name,
            Name = t.Name,
            Expression = t.Expression,
            PeriodsValue = t.PeriodsValue,
            AccountCode = t.AccountCode,
            AnnexCode = t.AnnexCode,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
