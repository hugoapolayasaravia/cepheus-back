using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.GetHorariosSubAreasPaginated
{
    public class GetHorariosSubAreasPaginatedQuery : PagedRequest, IRequest<PagedResult<HorarioSubAreaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
