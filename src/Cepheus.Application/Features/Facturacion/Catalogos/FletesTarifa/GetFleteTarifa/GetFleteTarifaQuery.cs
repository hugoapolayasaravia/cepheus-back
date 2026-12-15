using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.GetFleteTarifa
{
    public record GetFleteTarifaQuery(
        string FleteCode,
        string PlantaCode,
        string ProductoTipoCode,
        string ProductoCode,
        string TransportistaCode
    ) : IRequest<FleteTarifaResponse>;
}
