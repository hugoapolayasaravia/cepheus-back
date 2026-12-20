using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.GetSubAreasHorasAl40Paginated
{
    public class GetSubAreasHorasAl40PaginatedQuery : PagedRequest, IRequest<PagedResult<SubAreaHoraAl40Response>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
