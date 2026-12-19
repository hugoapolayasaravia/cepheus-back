using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Tasas de AFP (RRHH / parámetros de planilla).</summary>
    public class AfpTasa : IAuditableEntity
    {
        public int Id { get; set; }
        public string AfpCode { get; set; } = default!;
        public Afp Afp { get; set; } = default!;
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public decimal MandatoryContribution { get; set; }
        public decimal DisabilityInsurance { get; set; }
        public decimal VariableCommission { get; set; }
        public decimal? FixedCommission { get; set; }
        public decimal? BalanceCommission { get; set; }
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
