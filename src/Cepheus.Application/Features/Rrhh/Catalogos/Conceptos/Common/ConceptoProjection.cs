using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common
{
    internal static class ConceptoProjection
    {
        public static readonly Expression<Func<Concepto, ConceptoResponse>> Select = t => new ConceptoResponse
        {
            Code = t.Code,
            Name = t.Name,
            ShortName = t.ShortName,
            AffectsCts = t.AffectsCts,
            AffectsVacation = t.AffectsVacation,
            AffectsGratification = t.AffectsGratification,
            IsProfitShare = t.IsProfitShare,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
