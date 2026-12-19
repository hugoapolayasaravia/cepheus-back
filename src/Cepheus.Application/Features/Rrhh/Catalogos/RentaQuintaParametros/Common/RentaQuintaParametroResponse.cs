namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.Common
{
    public class RentaQuintaParametroResponse
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string TipoPlanillaCode { get; set; } = default!;
        public string? TipoPlanillaName { get; set; }
        public decimal UitAmount { get; set; }
        public int PeriodsPerYear { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
