using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Rrhh.Catalogos
{
    /// <summary>Fórmulas de planilla (RRHH / parámetros de planilla).</summary>
    public class FormulaPlanilla : IAuditableEntity
    {
        public string Code { get; set; } = default!;
        public string FormulaType { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;
        public TipoTrabajador TipoTrabajador { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Expression { get; set; } = default!;
        public int PeriodsValue { get; set; }
        public string? AccountCode { get; set; }
        public string? AnnexCode { get; set; }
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
