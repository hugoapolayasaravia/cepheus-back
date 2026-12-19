using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.GetConceptosPaginated
{
    public class GetConceptosPaginatedQuery : PagedRequest, IRequest<PagedResult<ConceptoResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
