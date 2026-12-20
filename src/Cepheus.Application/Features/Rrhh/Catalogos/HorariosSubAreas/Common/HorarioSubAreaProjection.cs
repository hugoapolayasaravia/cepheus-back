using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common
{
    internal static class HorarioSubAreaProjection
    {
        public static readonly Expression<Func<HorarioSubArea, HorarioSubAreaResponse>> Select = t => new HorarioSubAreaResponse
        {
            Id = t.Id,
            SubAreaCode = t.SubAreaCode,
            SubAreaName = t.SubArea.Name,
            HorarioCode = t.HorarioCode,
            HorarioName = t.Horario.Name,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
