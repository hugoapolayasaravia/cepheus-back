using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>Parámetro que usa una opción de fórmula. Legacy: dbo.pln_formula_parametro.</summary>
public class PlaniFormulaParametro : IAuditableEntity
{
    public string ConceptoCode { get; set; } = default!;
    public string OpcionCode { get; set; } = default!;
    public PlaniFormulaOpcion Opcion { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Descripcion { get; set; } = default!;
    public string? ValorDefault { get; set; }
    public string TipoDato { get; set; } = "decimal";
    public bool Obligatorio { get; set; } = true;
    public string? Origen { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

}
