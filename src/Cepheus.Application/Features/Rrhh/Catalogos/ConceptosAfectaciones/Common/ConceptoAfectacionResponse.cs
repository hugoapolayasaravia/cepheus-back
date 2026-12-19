namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.Common
{
    public class ConceptoAfectacionResponse
    {
        public int Id { get; set; }
        public string ConceptoCode { get; set; } = default!;
        public string? ConceptoName { get; set; }
        public string Side { get; set; } = default!;
        public string AfectoConceptoCode { get; set; } = default!;
        public string? AfectoConceptoName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
