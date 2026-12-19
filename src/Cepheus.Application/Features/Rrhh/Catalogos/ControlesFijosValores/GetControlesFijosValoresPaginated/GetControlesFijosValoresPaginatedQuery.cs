using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common;
using MediatR;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.GetControlesFijosValoresPaginated
{
    public class GetControlesFijosValoresPaginatedQuery : PagedRequest, IRequest<PagedResult<ControlFijoValorResponse>>
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
