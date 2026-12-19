using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.GetRentaQuintaParametrosPaginated
{
    public class GetRentaQuintaParametrosPaginatedQuery : PagedRequest, IRequest<PagedResult<RentaQuintaParametroResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
