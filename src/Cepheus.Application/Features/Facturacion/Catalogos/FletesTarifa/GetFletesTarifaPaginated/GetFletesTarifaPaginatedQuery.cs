using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.GetFletesTarifaPaginated
{
    public class GetFletesTarifaPaginatedQuery : PagedRequest, IRequest<PagedResult<FleteTarifaResponse>>
    {
        public string? FleteCode { get; set; }
        public string? PlantaCode { get; set; }
        public string? ProductoTipoCode { get; set; }
        public string? ProductoCode { get; set; }
        public string? TransportistaCode { get; set; }
    }
}
