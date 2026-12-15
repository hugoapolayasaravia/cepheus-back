using MediatR;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.DeleteFleteTarifa
{
    public record DeleteFleteTarifaCommand(
        string FleteCode,
        string PlantaCode,
        string ProductoTipoCode,
        string ProductoCode,
        string TransportistaCode
    ) : IRequest;
}
