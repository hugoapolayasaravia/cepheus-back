using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common
{
    internal static class SubAreaProjection
    {
        public static readonly Expression<Func<SubArea, SubAreaResponse>> Select = t => new SubAreaResponse
        {
            Code = t.Code,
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
