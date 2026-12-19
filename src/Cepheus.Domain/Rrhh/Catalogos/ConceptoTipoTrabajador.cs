using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Conceptos por tipo de trabajador (RRHH / parámetros de planilla).</summary>
    public class ConceptoTipoTrabajador : IAuditableEntity
    {
        public int Id { get; set; }
        public string TipoTrabajadorCode { get; set; } = default!;
        public TipoTrabajador TipoTrabajador { get; set; } = default!;
        public string ConceptoCode { get; set; } = default!;
        public Concepto Concepto { get; set; } = default!;
        public string? AccountCode { get; set; }
        public string? AnnexCode { get; set; }
        public bool IsFixedIncome { get; set; }
        public int SortOrder { get; set; }
        public int SecondarySortOrder { get; set; }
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
