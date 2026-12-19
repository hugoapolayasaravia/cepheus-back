using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.GetMotivosDiaPaginated
{
    public class GetMotivosDiaPaginatedQuery : PagedRequest, IRequest<PagedResult<MotivoDiaResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
