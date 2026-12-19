using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.UpdateRentaQuintaParametro
{
    public record UpdateRentaQuintaParametroCommand(
        int Id,
        int Year,
        string TipoPlanillaCode,
        decimal UitAmount,
        int PeriodsPerYear,
        byte[] RowVersion
    ) : IRequest<RentaQuintaParametroResponse>;
}
