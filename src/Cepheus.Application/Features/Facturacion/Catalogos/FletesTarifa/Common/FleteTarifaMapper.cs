using Cepheus.Domain.Facturacion.Catalogos;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.Common
{
    public static class FleteTarifaMapper
    {
        public static FleteTarifaResponse ToResponse(FleteTarifa t) => new()
        {
            FleteCode = t.FleteCode,
            PlantaCode = t.PlantaCode,
            ProductoTipoCode = t.ProductoTipoCode,
            ProductoCode = t.ProductoCode,
            TransportistaCode = t.TransportistaCode,
            Amount = t.Amount,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            UpdatedBy = t.UpdatedBy,
            RowVersion = t.RowVersion
        };
    }
}
