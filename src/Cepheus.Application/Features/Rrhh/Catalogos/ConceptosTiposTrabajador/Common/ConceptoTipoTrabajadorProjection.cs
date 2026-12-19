using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common
{
    internal static class ConceptoTipoTrabajadorProjection
    {
        public static readonly Expression<Func<ConceptoTipoTrabajador, ConceptoTipoTrabajadorResponse>> Select = t => new ConceptoTipoTrabajadorResponse
        {
            Id = t.Id,
            TipoTrabajadorCode = t.TipoTrabajadorCode,
            TipoTrabajadorName = t.TipoTrabajador.Name,
            ConceptoCode = t.ConceptoCode,
            ConceptoName = t.Concepto.Name,
            AccountCode = t.AccountCode,
            AnnexCode = t.AnnexCode,
            IsFixedIncome = t.IsFixedIncome,
            SortOrder = t.SortOrder,
            SecondarySortOrder = t.SecondarySortOrder,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
