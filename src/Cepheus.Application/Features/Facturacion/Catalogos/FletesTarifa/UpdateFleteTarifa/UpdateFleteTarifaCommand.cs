using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.UpdateFleteTarifa
{
    public record UpdateFleteTarifaCommand(
        string FleteCode,
        string PlantaCode,
        string ProductoTipoCode,
        string ProductoCode,
        string TransportistaCode,
        decimal Amount,
        byte[] RowVersion
    ) : IRequest<FleteTarifaResponse>;
}
