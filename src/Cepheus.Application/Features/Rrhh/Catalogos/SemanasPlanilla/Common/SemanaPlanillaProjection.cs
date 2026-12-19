using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common
{
    internal static class SemanaPlanillaProjection
    {
        public static readonly Expression<Func<SemanaPlanilla, SemanaPlanillaResponse>> Select = t => new SemanaPlanillaResponse
        {
            Id = t.Id,
            Year = t.Year,
            Code = t.Code,
            StartDate = t.StartDate,
            EndDate = t.EndDate,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
