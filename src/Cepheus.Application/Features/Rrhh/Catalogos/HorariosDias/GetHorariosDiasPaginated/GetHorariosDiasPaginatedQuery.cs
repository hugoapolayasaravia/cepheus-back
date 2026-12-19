using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.GetHorariosDiasPaginated
{
    public class GetHorariosDiasPaginatedQuery : PagedRequest, IRequest<PagedResult<HorarioDiaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
