using Cepheus.Application.Features.Contabilidad.Maestros.PlantillasAsiento.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Maestros.PlantillasAsiento.CreatePlantillaAsiento
{
    public record CreatePlantillaAsientoCommand(
        string Name,
        ProcesoAsiento Process,
        string TipoAsientoCode,
        string? PurchaseAccountCode,
        List<PlantillaAsientoLineaInput> Lines,
        string? ComprobantePagoCode = null,
        string? DescriptionText = null,
        string? PlantaCode = null
    ) : IRequest<PlantillaAsientoResponse>, IPlantillaAsientoCabecera;
}
