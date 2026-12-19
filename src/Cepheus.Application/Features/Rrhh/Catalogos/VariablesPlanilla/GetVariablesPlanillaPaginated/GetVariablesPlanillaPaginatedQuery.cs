using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.GetVariablesPlanillaPaginated
{
    public class GetVariablesPlanillaPaginatedQuery : PagedRequest, IRequest<PagedResult<VariablePlanillaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
