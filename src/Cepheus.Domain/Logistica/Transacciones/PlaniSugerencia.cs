using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Línea de sugerencia de compra generada por una corrida. Legacy: dbo.pln_sugerencia.
/// NumeroOrden es el correlativo 0001.. dentro de la corrida. Como el legacy, se genera una línea por cada
/// artículo calculado; las que no disparan tienen CantidadSugerida = 0 y la pantalla las oculta.
/// </summary>
public class PlaniSugerencia : IAuditableEntity
{
    public long Id { get; set; }
    public int CorridaId { get; set; }
    public PlaniCorrida Corrida { get; set; } = default!;
    public string NumeroOrden { get; set; } = default!;
    public string ArticuloCode { get; set; } = default!;
    public Articulo Articulo { get; set; } = default!;

    public string? SubFamiliaCode { get; set; }
    public string? ProveedorCode { get; set; }
    public string? PlanificadorCode { get; set; }
    public MetodoPlanificacion? Metodo { get; set; }
    public AbcClass? Abc { get; set; }

    public decimal StockActual { get; set; }
    public decimal StockTransito { get; set; }
    public decimal StockPrevisto { get; set; }
    public decimal PuntoPedido { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal StockMaximo { get; set; }
    public decimal CantidadSugerida { get; set; }
    public decimal PrecioPromedio { get; set; }
    public decimal ValorSugerido { get; set; }

    public DateTime FechaGeneracion { get; set; }
    public DateTime? FechaEntregaEstimada { get; set; }
    public EstadoPlaniSugerencia Estado { get; set; } = EstadoPlaniSugerencia.Pendiente;
    public string? Motivo { get; set; }

    /// <summary>Pedido generado desde esta sugerencia (Estado = Procesada). Código '7' + 5 dígitos, de la planta de la corrida.</summary>
    public string? PedidoCode { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

}
