using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.GetConceptosTiposTrabajadorPaginated
{
    public class GetConceptosTiposTrabajadorPaginatedQuery : PagedRequest, IRequest<PagedResult<ConceptoTipoTrabajadorResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
