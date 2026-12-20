using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Horarios por subárea (RRHH / parámetros de planilla).</summary>
    public class HorarioSubArea : IAuditableEntity
    {
        public int Id { get; set; }
        public string SubAreaCode { get; set; } = default!;
        public SubArea SubArea { get; set; } = default!;
        public string HorarioCode { get; set; } = default!;
        public Horario Horario { get; set; } = default!;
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
