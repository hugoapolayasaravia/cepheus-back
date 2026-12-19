namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.Common
{
    public class ConceptoTipoTrabajadorResponse
    {
        public int Id { get; set; }
        public string TipoTrabajadorCode { get; set; } = default!;
        public string? TipoTrabajadorName { get; set; }
        public string ConceptoCode { get; set; } = default!;
        public string? ConceptoName { get; set; }
        public string? AccountCode { get; set; }
        public string? AnnexCode { get; set; }
        public bool IsFixedIncome { get; set; }
        public int SortOrder { get; set; }
        public int SecondarySortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
