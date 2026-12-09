using Cepheus.Domain.Logistica.Transacciones;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;

public static class FiltroMapper
{
    public static PlaniFiltroResponse ToResponse(PlaniFiltro f) => new(
        f.Id, f.PlantaCode, f.Nombre, f.Metodo, f.Abc, f.Familia, f.SubFamilia, f.Proveedor,
        f.FamiliaExcluir, f.SubFamiliaExcluir, f.ArticuloDesde, f.ArticuloHasta,
        f.ConConsumo, f.ConStock, f.ConCompra, f.TodosActivos, f.IsActive, f.CreatedAt, f.CreatedBy);
}
