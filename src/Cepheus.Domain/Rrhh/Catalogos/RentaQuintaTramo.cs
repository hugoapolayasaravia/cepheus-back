using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Tramos de renta de 5ta (RRHH / parámetros de planilla).</summary>
    public class RentaQuintaTramo : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public int Sequence { get; set; }
        public decimal FromUit { get; set; }
        public decimal? ToUit { get; set; }
        public decimal Rate { get; set; }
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
