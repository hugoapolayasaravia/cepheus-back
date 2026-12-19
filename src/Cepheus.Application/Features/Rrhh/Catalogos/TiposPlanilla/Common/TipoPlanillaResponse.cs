namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.Common
{
    public class TipoPlanillaResponse
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal HoursPerPeriod { get; set; }
        public int DaysPerPeriod { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
