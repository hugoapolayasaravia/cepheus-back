using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Parámetros de planificación de un artículo en una planta (lead time, consumo, stock, lote, proveedor, planificador).
/// Legacy: dbo.pln_articulo_param, que se sincronizaba con MArticulos en cada corrida (MERGE).
/// PK (PlantaCode, ArticuloCode). El código del artículo es char(7): el legacy lo guardaba como varchar(30) y lo
/// recortaba con LEFT(...,7) en cada consulta.
/// Los valores de Consumo/StockSeguridad/Lote/Multiplo son parámetros del planificador; el motor los lee y
/// escribe solo LeadTimeReal, PuntoPedido, StockMinimo y StockMaximo (igual que el legacy).
/// </summary>
public class PlaniArticuloParam : IAuditableEntity
{
    public string PlantaCode { get; set; } = default!;
    public Planta Planta { get; set; } = default!;
    public string ArticuloCode { get; set; } = default!;
    public Articulo Articulo { get; set; } = default!;

    public string? DescripcionArticulo { get; set; }
    public string? UnidadCode { get; set; }
    public string? SubFamiliaCode { get; set; }
    public MetodoPlanificacion? Metodo { get; set; }
    public string? TipoArticuloCode { get; set; }
    public AbcClass? Abc { get; set; }
    public string? FabricanteCode { get; set; }

    public decimal? LeadTimePactado { get; set; }
    public decimal? LeadTimeReal { get; set; }
    public decimal? ConsumoProm3 { get; set; }
    public decimal? ConsumoProm12 { get; set; }
    public decimal? ConsumoPromUsado { get; set; }
    public decimal? DesviacionConsumo { get; set; }
    public decimal? StockSeguridad { get; set; }
    public decimal? PuntoPedido { get; set; }
    public decimal? StockMinimo { get; set; }
    public decimal? StockMaximo { get; set; }
    public decimal? LoteCompra { get; set; }
    public decimal? MultiploCompra { get; set; }
    public decimal? PrecioPromedio { get; set; }

    public string? ProveedorCode { get; set; }
    public string? PlanificadorCode { get; set; }

    /// <summary>CONSUMO, COMPRA, COMBINADO o SIN MOVIMIENTO (legacy des_origen).</summary>
    public string? Origen { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

}
