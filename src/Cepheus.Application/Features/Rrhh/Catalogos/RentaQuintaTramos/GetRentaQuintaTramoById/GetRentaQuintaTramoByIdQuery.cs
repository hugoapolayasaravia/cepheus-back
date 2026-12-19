using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.GetRentaQuintaTramoById
{
    public record GetRentaQuintaTramoByIdQuery(int Id) : IRequest<RentaQuintaTramoResponse>;
}
