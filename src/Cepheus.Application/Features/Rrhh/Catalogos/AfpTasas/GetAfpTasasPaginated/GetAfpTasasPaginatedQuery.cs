using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.GetAfpTasasPaginated
{
    public class GetAfpTasasPaginatedQuery : PagedRequest, IRequest<PagedResult<AfpTasaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
