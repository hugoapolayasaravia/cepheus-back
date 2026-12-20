using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.GetSubAreasRefrigeriosPaginated
{
    public class GetSubAreasRefrigeriosPaginatedQuery : PagedRequest, IRequest<PagedResult<SubAreaRefrigerioResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
