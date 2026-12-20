using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.GetSubAreasPaginated
{
    public class GetSubAreasPaginatedQuery : PagedRequest, IRequest<PagedResult<SubAreaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
