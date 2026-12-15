using Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.CreateFleteTarifa
{
    public record CreateFleteTarifaCommand(
        string FleteCode,
        string PlantaCode,
        string ProductoTipoCode,
        string ProductoCode,
        string? TransportistaCode,
        decimal Amount
    ) : IRequest<FleteTarifaResponse>;
}
