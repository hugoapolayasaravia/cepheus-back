using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.UpdateAfpTasa
{
    public record UpdateAfpTasaCommand(
        int Id,
        string AfpCode,
        DateTime ValidFrom,
        DateTime? ValidTo,
        decimal MandatoryContribution,
        decimal DisabilityInsurance,
        decimal VariableCommission,
        decimal? FixedCommission,
        decimal? BalanceCommission,
        byte[] RowVersion
    ) : IRequest<AfpTasaResponse>;
}
