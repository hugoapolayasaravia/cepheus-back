namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.Common
{
    public class RentaQuintaTramoResponse
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public int Sequence { get; set; }
        public decimal FromUit { get; set; }
        public decimal? ToUit { get; set; }
        public decimal Rate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
