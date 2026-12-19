using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.GetTiposConceptoPaginated
{
    public class GetTiposConceptoPaginatedQuery : PagedRequest, IRequest<PagedResult<TipoConceptoResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
