using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.CreateRentaQuintaTramo
{
    public record CreateRentaQuintaTramoCommand(int Year,
        int Sequence,
        decimal FromUit,
        decimal? ToUit,
        decimal Rate
    ) : IRequest<RentaQuintaTramoResponse>;
}
