using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>
    /// Marca de semana cerrada para un tipo de trabajador: mientras exista, la planilla no se vuelve a procesar.
    /// Quién y cuándo cerró quedan en los campos de auditoría.
    /// </summary>
    public class PlanillaCierre : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;

        /// <summary>Código del asiento contable de la planilla (año+mes+tipo+número); vacío si no se generó.</summary>
        public string? AsientoContable { get; set; }

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
