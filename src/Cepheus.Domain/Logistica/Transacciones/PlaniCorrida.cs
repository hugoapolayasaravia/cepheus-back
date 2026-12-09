using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Corrida de planificación de compras de una planta para un período (AAAAMM). Legacy: dbo.pln_corrida.
/// Identificada por (PlantaCode, PeriodCode, NumeroProceso); NumeroProceso es el correlativo 0001.. dentro del período.
/// Guarda la "foto" de los parámetros con que se calculó (factor, meses de historia, política) para poder auditarla.
/// Quién la ejecutó queda en CreatedBy.
/// </summary>
public class PlaniCorrida : IAuditableEntity
{
    public int Id { get; set; }
    public string PlantaCode { get; set; } = default!;
    public Planta Planta { get; set; } = default!;
    public string PeriodCode { get; set; } = default!;
    public string NumeroProceso { get; set; } = default!;

    public DateTime FechaCierre { get; set; }
    public decimal FactorColchon { get; set; }
    public int MesesHistoria { get; set; }
    public int NumComprasLeadTime { get; set; }
    public PoliticaOutlier Politica { get; set; }

    public EstadoPlaniCorrida Estado { get; set; } = EstadoPlaniCorrida.EnProceso;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }

    public int? ArticulosProcesados { get; set; }
    public int? ArticulosConSugerencia { get; set; }
    public int? LineasSugeridas { get; set; }
    public decimal? ImporteTotalSugerido { get; set; }

    public string? Observacion { get; set; }

    public int? FiltroId { get; set; }
    public PlaniFiltro? Filtro { get; set; }
    /// <summary>Nombre del filtro al momento de la corrida (el filtro puede borrarse después).</summary>
    public string? FiltroNombre { get; set; }
    /// <summary>Método(s) planificados en la corrida; null = todos.</summary>
    public string? FiltroMetodo { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<PlaniCalculo> Calculos { get; set; } = new List<PlaniCalculo>();
    public ICollection<PlaniSugerencia> Sugerencias { get; set; } = new List<PlaniSugerencia>();
}
