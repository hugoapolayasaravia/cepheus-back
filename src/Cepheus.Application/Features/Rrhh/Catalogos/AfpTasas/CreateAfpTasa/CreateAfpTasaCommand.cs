using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.CreateAfpTasa
{
    public record CreateAfpTasaCommand(string AfpCode,
        DateTime ValidFrom,
        DateTime? ValidTo,
        decimal MandatoryContribution,
        decimal DisabilityInsurance,
        decimal VariableCommission,
        decimal? FixedCommission,
        decimal? BalanceCommission
    ) : IRequest<AfpTasaResponse>;
}
