using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CreateFiltro;

/// <summary>
/// Crea un filtro. Metodo, Abc, Familia, SubFamilia, Proveedor y las exclusiones son listas separadas por coma
/// (vacío o "TODOS" = sin restricción).
/// </summary>
public sealed record CreateFiltroCommand(
    string PlantaCode,
    string Nombre,
    string? Metodo,
    string? Abc,
    string? Familia,
    string? SubFamilia,
    string? Proveedor,
    string? FamiliaExcluir,
    string? SubFamiliaExcluir,
    string? ArticuloDesde,
    string? ArticuloHasta,
    bool ConConsumo = true,
    bool ConStock = true,
    bool ConCompra = false,
    bool TodosActivos = false) : IRequest<PlaniFiltroResponse>;
