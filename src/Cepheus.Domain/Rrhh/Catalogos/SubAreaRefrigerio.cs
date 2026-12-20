using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Refrigerios por subárea (RRHH / parámetros de planilla).</summary>
    public class SubAreaRefrigerio : IAuditableEntity
    {
        public int Id { get; set; }
        public string SubAreaCode { get; set; } = default!;
        public SubArea SubArea { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;
        public TipoTrabajador TipoTrabajador { get; set; } = default!;
        public bool HasLunch { get; set; }
        public int LunchMinutes { get; set; }
        public bool HasDinner { get; set; }
        public int DinnerMinutes { get; set; }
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
