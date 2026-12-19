using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.GetControlesFijosPaginated
{
    public class GetControlesFijosPaginatedQuery : PagedRequest, IRequest<PagedResult<ControlFijoResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
