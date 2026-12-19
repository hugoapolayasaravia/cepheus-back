using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.GetRentaQuintaTramosPaginated
{
    public class GetRentaQuintaTramosPaginatedQuery : PagedRequest, IRequest<PagedResult<RentaQuintaTramoResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
