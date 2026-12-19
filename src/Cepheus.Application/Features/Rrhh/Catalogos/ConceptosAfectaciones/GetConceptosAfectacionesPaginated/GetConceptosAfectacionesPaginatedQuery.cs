using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.GetConceptosAfectacionesPaginated
{
    public class GetConceptosAfectacionesPaginatedQuery : PagedRequest, IRequest<PagedResult<ConceptoAfectacionResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
