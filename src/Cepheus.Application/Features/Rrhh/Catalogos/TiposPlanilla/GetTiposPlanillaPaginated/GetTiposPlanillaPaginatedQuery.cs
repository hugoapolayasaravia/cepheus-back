using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.GetTiposPlanillaPaginated
{
    public class GetTiposPlanillaPaginatedQuery : PagedRequest, IRequest<PagedResult<TipoPlanillaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
