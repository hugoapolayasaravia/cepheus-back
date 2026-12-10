using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Articulos.GetArticulosPlani;

/// <summary>
/// Artículos activos con sus parámetros de planificación en una planta (mínimo, máximo, lote, múltiplo, stock de
/// seguridad, lead time y consumos de la última corrida). Search busca en código o descripción; Metodo = CPM, STM o SIC.
/// </summary>
public sealed class GetArticulosPlaniQuery : PagedRequest, IRequest<PagedResult<ArticuloPlaniResponse>>
{
    public string PlantaCode { get; set; } = string.Empty;
    public string? Search { get; set; }
    public string? Metodo { get; set; }
}

public sealed record ArticuloPlaniResponse(
    string ArticuloCode,
    string ArticuloName,
    string UnidadMedidaCode,
    string? SubFamiliaCode,
    string? Metodo,
    string? Abc,
    bool TieneStockEnPlanta,
    decimal StockActual,
    decimal StockMinimo,
    decimal StockMaximo,
    decimal LeadTimePactado,
    decimal? LeadTimeReal,
    decimal? ConsumoProm3,
    decimal? ConsumoProm12,
    decimal StockSeguridad,
    decimal LoteCompra,
    decimal MultiploCompra,
    string? ProveedorCode);
