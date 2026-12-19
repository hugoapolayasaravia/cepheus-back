using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Afectaciones de conceptos (RRHH / parámetros de planilla).</summary>
    public class ConceptoAfectacion : IAuditableEntity
    {
        public int Id { get; set; }
        public string ConceptoCode { get; set; } = default!;
        public Concepto Concepto { get; set; } = default!;
        public string Side { get; set; } = default!;
        public string AfectoConceptoCode { get; set; } = default!;
        public Concepto AfectoConcepto { get; set; } = default!;
        public bool IsActive { get; set; } = true;

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
