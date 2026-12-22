using Cepheus.Domain.Comun;
using Cepheus.Domain.Rrhh.Catalogos;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>
    /// Horario que trabaja una persona en una semana del calendario de planilla (legacy: THorSemTrabajador).
    /// Una fila por trabajador y semana.
    /// </summary>
    public class HorarioSemanaTrabajador : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public Trabajador Trabajador { get; set; } = default!;
        public string HorarioCode { get; set; } = default!;
        public Horario Horario { get; set; } = default!;

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
