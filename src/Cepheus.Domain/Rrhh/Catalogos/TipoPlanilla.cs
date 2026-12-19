using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>
    /// Tipos de planilla (RRHH / parámetros de planilla). El código lo define el usuario porque el cálculo y los archivos
    /// de SUNAT lo usan tal cual (código legacy).
    /// </summary>
    public class TipoPlanilla : IAuditableEntity
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal HoursPerPeriod { get; set; }
        public int DaysPerPeriod { get; set; }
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
