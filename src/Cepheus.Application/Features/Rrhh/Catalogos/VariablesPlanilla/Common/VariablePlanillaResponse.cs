namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.Common
{
    public class VariablePlanillaResponse
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Kind { get; set; } = default!;
        public decimal? Value { get; set; }
        public string? ConceptType { get; set; }
        public string? Definition { get; set; }
        public bool AvailableInPayroll { get; set; }
        public bool AvailableInCts { get; set; }
        public bool AvailableInGratification { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
