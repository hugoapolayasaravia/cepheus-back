using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common
{
    internal static class SubAreaHoraAl40Projection
    {
        public static readonly Expression<Func<SubAreaHoraAl40, SubAreaHoraAl40Response>> Select = t => new SubAreaHoraAl40Response
        {
            Id = t.Id,
            SubAreaCode = t.SubAreaCode,
            SubAreaName = t.SubArea.Name,
            StartTime = t.StartTime,
            EndTime = t.EndTime,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
