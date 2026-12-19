using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common
{
    internal static class VariablePlanillaProjection
    {
        public static readonly Expression<Func<VariablePlanilla, VariablePlanillaResponse>> Select = t => new VariablePlanillaResponse
        {
            Code = t.Code,
            Name = t.Name,
            Kind = t.Kind,
            Value = t.Value,
            ConceptType = t.ConceptType,
            Definition = t.Definition,
            AvailableInPayroll = t.AvailableInPayroll,
            AvailableInCts = t.AvailableInCts,
            AvailableInGratification = t.AvailableInGratification,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
