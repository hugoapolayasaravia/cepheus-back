using Cepheus.Domain.Comun;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>Horas calculadas de una persona en una semana (legacy: thoras_trabajadas).</summary>
    public class HorasSemanaTrabajador : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public Trabajador Trabajador { get; set; } = default!;

        public decimal OrdinaryHours { get; set; }
        public decimal Overtime25Hours { get; set; }
        public decimal Overtime35Hours { get; set; }
        public decimal Overtime40Hours { get; set; }
        public decimal RestHolidayHours { get; set; }
        public decimal CompensatedHours { get; set; }
        public int DaysWorked { get; set; }
        public decimal Dominical { get; set; }

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
