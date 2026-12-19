using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.GetSemanasPlanillaPaginated
{
    public class GetSemanasPlanillaPaginatedQuery : PagedRequest, IRequest<PagedResult<SemanaPlanillaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
