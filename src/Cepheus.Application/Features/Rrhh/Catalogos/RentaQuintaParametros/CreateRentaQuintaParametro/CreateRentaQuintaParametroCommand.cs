using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.CreateRentaQuintaParametro
{
    public record CreateRentaQuintaParametroCommand(int Year,
        string TipoPlanillaCode,
        decimal UitAmount,
        int PeriodsPerYear
    ) : IRequest<RentaQuintaParametroResponse>;
}
