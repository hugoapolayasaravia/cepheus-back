using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common
{
    internal static class ConceptoAfectacionProjection
    {
        public static readonly Expression<Func<ConceptoAfectacion, ConceptoAfectacionResponse>> Select = t => new ConceptoAfectacionResponse
        {
            Id = t.Id,
            ConceptoCode = t.ConceptoCode,
            ConceptoName = t.Concepto.Name,
            Side = t.Side,
            AfectoConceptoCode = t.AfectoConceptoCode,
            AfectoConceptoName = t.AfectoConcepto.Name,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
