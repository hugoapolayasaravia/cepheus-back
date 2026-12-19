using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.GetFormulasPlanillaPaginated
{
    public class GetFormulasPlanillaPaginatedQuery : PagedRequest, IRequest<PagedResult<FormulaPlanillaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
