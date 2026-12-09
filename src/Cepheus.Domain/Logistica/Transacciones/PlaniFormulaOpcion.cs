using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Maestros;

namespace Cepheus.Domain.Logistica.Transacciones;

/// <summary>
/// Variante (A, B, C, D) de la fórmula de un concepto. Solo una por concepto está activa (IsActive).
/// Legacy: dbo.pln_formula_opcion. des_expresion_sql no se migra: el motor ya no ejecuta SQL dinámico.
/// </summary>
public class PlaniFormulaOpcion : IAuditableEntity
{
    public string ConceptoCode { get; set; } = default!;
    public PlaniFormulaConcepto Concepto { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Descripcion { get; set; } = default!;
    public string Formula { get; set; } = default!;
    public bool IsActive { get; set; }
    public bool RequiereParametros { get; set; }
    public string? DescripcionParametros { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public byte[] RowVersion { get; set; } = default!;
    public ICollection<PlaniFormulaParametro> Parametros { get; set; } = new List<PlaniFormulaParametro>();
}
