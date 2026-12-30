using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>
    /// Importe de una persona para una semana que no sale de su ficha ni del tareo. Code de 3 caracteres es una
    /// variable de fórmula (PRS, CMD, T5T...); de 5 caracteres es un concepto con importe digitado (A0061).
    /// </summary>
    public class PlanillaNovedad : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public string Code { get; set; } = default!;
        public decimal Amount { get; set; }

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
