using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.GetRentaQuintaParametroById
{
    public record GetRentaQuintaParametroByIdQuery(int Id) : IRequest<RentaQuintaParametroResponse>;
}
