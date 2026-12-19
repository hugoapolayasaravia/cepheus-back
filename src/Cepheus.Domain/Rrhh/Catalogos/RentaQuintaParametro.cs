using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Parámetros de renta de 5ta (RRHH / parámetros de planilla).</summary>
    public class RentaQuintaParametro : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string TipoPlanillaCode { get; set; } = default!;
        public TipoPlanilla TipoPlanilla { get; set; } = default!;
        public decimal UitAmount { get; set; }
        public int PeriodsPerYear { get; set; }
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
