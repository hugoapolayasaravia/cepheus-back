using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Consumo mensual histórico de un artículo en una planta (suma de vales de salida procesados, sin transferencias).
/// Legacy: dbo.pln_consumo_hist, que se reconstruía por planta en cada corrida. PK (Planta, Artículo, Período).
/// </summary>
public class PlaniConsumoHist : IAuditableEntity
{
    public string PlantaCode { get; set; } = default!;
    public string ArticuloCode { get; set; } = default!;
    public Articulo Articulo { get; set; } = default!;
    public string PeriodCode { get; set; } = default!;
    public decimal Consumo { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

}
