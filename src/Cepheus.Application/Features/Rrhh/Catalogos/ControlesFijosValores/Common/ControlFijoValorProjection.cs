using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common
{
    internal static class ControlFijoValorProjection
    {
        public static readonly Expression<Func<ControlFijoValor, ControlFijoValorResponse>> Select = t => new ControlFijoValorResponse
        {
            Id = t.Id,
            ControlFijoCode = t.ControlFijoCode,
            ControlFijoName = t.ControlFijo.Name,
            Value = t.Value,
            ValidFrom = t.ValidFrom,
            ValidTo = t.ValidTo,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
