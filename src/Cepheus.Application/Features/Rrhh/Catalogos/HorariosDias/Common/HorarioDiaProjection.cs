using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common
{
    internal static class HorarioDiaProjection
    {
        public static readonly Expression<Func<HorarioDia, HorarioDiaResponse>> Select = t => new HorarioDiaResponse
        {
            Id = t.Id,
            HorarioCode = t.HorarioCode,
            HorarioName = t.Horario.Name,
            WeekDay = t.WeekDay,
            IsRestDay = t.IsRestDay,
            EntryTime = t.EntryTime,
            ExitTime = t.ExitTime,
            LunchStart = t.LunchStart,
            LunchEnd = t.LunchEnd,
            DinnerStart = t.DinnerStart,
            DinnerEnd = t.DinnerEnd,
            ToleranceMinutes = t.ToleranceMinutes,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
