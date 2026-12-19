using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Valores de controles fijos (RRHH / parámetros de planilla).</summary>
    public class ControlFijoValor : IAuditableEntity
    {
        public int Id { get; set; }
        public string ControlFijoCode { get; set; } = default!;
        public ControlFijo ControlFijo { get; set; } = default!;
        public decimal Value { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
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
