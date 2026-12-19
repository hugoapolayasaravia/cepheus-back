using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common
{
    internal static class RentaQuintaParametroProjection
    {
        public static readonly Expression<Func<RentaQuintaParametro, RentaQuintaParametroResponse>> Select = t => new RentaQuintaParametroResponse
        {
            Id = t.Id,
            Year = t.Year,
            TipoPlanillaCode = t.TipoPlanillaCode,
            TipoPlanillaName = t.TipoPlanilla.Name,
            UitAmount = t.UitAmount,
            PeriodsPerYear = t.PeriodsPerYear,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
