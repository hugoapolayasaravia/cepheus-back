using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>Bitácora de las corridas (INFO / ERROR). Legacy: dbo.pln_log.</summary>
public class PlaniLog
{
    public long Id { get; set; }
    public string? PlantaCode { get; set; }
    public int? CorridaId { get; set; }
    public string? ArticuloCode { get; set; }
    public string Origen { get; set; } = default!;
    public string Tipo { get; set; } = "INFO";
    public string Mensaje { get; set; } = default!;
    public DateTime Fecha { get; set; }
}
