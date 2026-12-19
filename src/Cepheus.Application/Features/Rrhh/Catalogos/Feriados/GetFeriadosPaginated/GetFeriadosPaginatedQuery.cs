using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.Feriados.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.GetFeriadosPaginated
{
    public class GetFeriadosPaginatedQuery : PagedRequest, IRequest<PagedResult<FeriadoResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
