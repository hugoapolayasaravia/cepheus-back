using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common
{
    internal static class SubAreaRefrigerioProjection
    {
        public static readonly Expression<Func<SubAreaRefrigerio, SubAreaRefrigerioResponse>> Select = t => new SubAreaRefrigerioResponse
        {
            Id = t.Id,
            SubAreaCode = t.SubAreaCode,
            SubAreaName = t.SubArea.Name,
            TipoTrabajadorCode = t.TipoTrabajadorCode,
            TipoTrabajadorName = t.TipoTrabajador.Name,
            HasLunch = t.HasLunch,
            LunchMinutes = t.LunchMinutes,
            HasDinner = t.HasDinner,
            DinnerMinutes = t.DinnerMinutes,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
