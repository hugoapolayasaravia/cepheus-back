using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.GetTopesHorasOrdinariasPaginated
{
    public class GetTopesHorasOrdinariasPaginatedQuery : PagedRequest, IRequest<PagedResult<TopeHorasOrdinariasResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
