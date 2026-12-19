using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common
{
    internal static class RentaQuintaTramoProjection
    {
        public static readonly Expression<Func<RentaQuintaTramo, RentaQuintaTramoResponse>> Select = t => new RentaQuintaTramoResponse
        {
            Id = t.Id,
            Year = t.Year,
            Sequence = t.Sequence,
            FromUit = t.FromUit,
            ToUit = t.ToUit,
            Rate = t.Rate,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
