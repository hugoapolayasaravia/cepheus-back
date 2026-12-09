using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Concepto calculable de la planificación y su fórmula activa. Legacy: dbo.pln_formula_concepto.
/// Conceptos que lee el motor: CP (consumo promedio), LT (lead time), PP (punto de pedido), SM (stock máximo), SS (stock de seguridad), CS (cantidad sugerida).
/// </summary>
public class PlaniFormulaConcepto : IAuditableEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? FormulaDefault { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public ICollection<PlaniFormulaOpcion> Opciones { get; set; } = new List<PlaniFormulaOpcion>();
}
