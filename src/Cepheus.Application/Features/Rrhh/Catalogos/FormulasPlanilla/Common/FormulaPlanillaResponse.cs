namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.Common
{
    public class FormulaPlanillaResponse
    {
        public string Code { get; set; } = default!;
        public string FormulaType { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;
        public string? TipoTrabajadorName { get; set; }
        public string Name { get; set; } = default!;
        public string Expression { get; set; } = default!;
        public int PeriodsValue { get; set; }
        public string? AccountCode { get; set; }
        public string? AnnexCode { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
