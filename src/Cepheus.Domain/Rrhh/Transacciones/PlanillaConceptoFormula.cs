using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>
    /// Fórmula con la que se calcula un concepto (legacy: mplanillas). La fila sin trabajador vale para todo el
    /// tipo; una fila con trabajador la reemplaza para esa persona. Sin código de fórmula = no se calcula.
    /// </summary>
    public class PlanillaConceptoFormula : IAuditableEntity
    {
        public int Id { get; set; }
        public string TipoTrabajadorCode { get; set; } = default!;
        public string? TrabajadorCode { get; set; }
        public string ConceptoCode { get; set; } = default!;   // A0031, C0007, P0001
        public string? FormulaCode { get; set; }

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
