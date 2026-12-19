using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Horarios por día (RRHH / parámetros de planilla).</summary>
    public class HorarioDia : IAuditableEntity
    {
        public int Id { get; set; }
        public string HorarioCode { get; set; } = default!;
        public Horario Horario { get; set; } = default!;
        public int WeekDay { get; set; }
        public bool IsRestDay { get; set; }
        public string? EntryTime { get; set; }
        public string? ExitTime { get; set; }
        public string? LunchStart { get; set; }
        public string? LunchEnd { get; set; }
        public string? DinnerStart { get; set; }
        public string? DinnerEnd { get; set; }
        public int ToleranceMinutes { get; set; }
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
