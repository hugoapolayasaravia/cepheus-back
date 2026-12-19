namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.Common
{
    public class ControlFijoValorResponse
    {
        public int Id { get; set; }
        public string ControlFijoCode { get; set; } = default!;
        public string? ControlFijoName { get; set; }
        public decimal Value { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
