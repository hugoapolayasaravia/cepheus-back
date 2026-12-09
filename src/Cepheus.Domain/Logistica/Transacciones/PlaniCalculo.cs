using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Resultado del cálculo de un artículo dentro de una corrida (una fila por artículo evaluado), incluya o no sugerencia.
/// Legacy: dbo.pln_calculo. Es la base del "detalle de cálculo" de la pantalla.
/// </summary>
public class PlaniCalculo : IAuditableEntity
{
    public long Id { get; set; }
    public int CorridaId { get; set; }
    public PlaniCorrida Corrida { get; set; } = default!;
    public string ArticuloCode { get; set; } = default!;
    public Articulo Articulo { get; set; } = default!;

    public MetodoPlanificacion? Metodo { get; set; }
    public AbcClass? Abc { get; set; }

    public decimal ConsumoPromedioUsado { get; set; }
    public decimal ConsumoDiario { get; set; }
    public decimal LeadTimeUsado { get; set; }
    public decimal StockSeguridad { get; set; }
    public decimal PuntoPedido { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal StockMaximo { get; set; }
    public decimal StockActual { get; set; }
    public decimal StockTransito { get; set; }
    public decimal StockPrevisto { get; set; }
    public decimal CantidadSugerida { get; set; }
    public decimal PrecioPromedio { get; set; }
    public decimal ValorSugerido { get; set; }

    public string? Motivo { get; set; }
    /// <summary>true si el artículo disparó una sugerencia de compra (CantidadSugerida &gt; 0).</summary>
    public bool Disparo { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

}
