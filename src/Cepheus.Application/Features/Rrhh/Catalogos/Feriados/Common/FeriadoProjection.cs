using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common
{
    internal static class FeriadoProjection
    {
        public static readonly Expression<Func<Feriado, FeriadoResponse>> Select = t => new FeriadoResponse
        {
            Id = t.Id,
            Date = t.Date,
            Name = t.Name,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
