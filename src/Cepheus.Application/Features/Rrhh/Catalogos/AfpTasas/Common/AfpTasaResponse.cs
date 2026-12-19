namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.Common
{
    public class AfpTasaResponse
    {
        public int Id { get; set; }
        public string AfpCode { get; set; } = default!;
        public string? AfpName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public decimal MandatoryContribution { get; set; }
        public decimal DisabilityInsurance { get; set; }
        public decimal VariableCommission { get; set; }
        public decimal? FixedCommission { get; set; }
        public decimal? BalanceCommission { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
