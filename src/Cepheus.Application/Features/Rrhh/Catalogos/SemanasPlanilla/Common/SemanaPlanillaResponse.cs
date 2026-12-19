namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.Common
{
    public class SemanaPlanillaResponse
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string Code { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
