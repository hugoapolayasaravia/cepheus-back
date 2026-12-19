namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.Common
{
    public class ControlFijoResponse
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string CalculationType { get; set; } = default!;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
