namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.Common
{
    public class ConceptoResponse
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? ShortName { get; set; }
        public bool AffectsCts { get; set; }
        public bool AffectsVacation { get; set; }
        public bool AffectsGratification { get; set; }
        public bool IsProfitShare { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
