using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.UpdateRentaQuintaTramo
{
    public record UpdateRentaQuintaTramoCommand(
        int Id,
        int Year,
        int Sequence,
        decimal FromUit,
        decimal? ToUit,
        decimal Rate,
        byte[] RowVersion
    ) : IRequest<RentaQuintaTramoResponse>;
}
