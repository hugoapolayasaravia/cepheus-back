using System.Linq.Expressions;
using Cepheus.Domain.Rrhh.Catalogos;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common
{
    internal static class AfpTasaProjection
    {
        public static readonly Expression<Func<AfpTasa, AfpTasaResponse>> Select = t => new AfpTasaResponse
        {
            Id = t.Id,
            AfpCode = t.AfpCode,
            AfpName = t.Afp.Name,
            ValidFrom = t.ValidFrom,
            ValidTo = t.ValidTo,
            MandatoryContribution = t.MandatoryContribution,
            DisabilityInsurance = t.DisabilityInsurance,
            VariableCommission = t.VariableCommission,
            FixedCommission = t.FixedCommission,
            BalanceCommission = t.BalanceCommission,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
