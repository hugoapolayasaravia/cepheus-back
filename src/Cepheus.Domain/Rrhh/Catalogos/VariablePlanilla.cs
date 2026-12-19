using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Variables de planilla (RRHH / parámetros de planilla).</summary>
    public class VariablePlanilla : IAuditableEntity
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Kind { get; set; } = default!;
        public decimal? Value { get; set; }
        public string? ConceptType { get; set; }
        public string? Definition { get; set; }
        public bool AvailableInPayroll { get; set; }
        public bool AvailableInCts { get; set; }
        public bool AvailableInGratification { get; set; }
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
