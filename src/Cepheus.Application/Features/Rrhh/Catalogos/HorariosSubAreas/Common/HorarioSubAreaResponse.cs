namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.Common
{
    public class HorarioSubAreaResponse
    {
        public int Id { get; set; }
        public string SubAreaCode { get; set; } = default!;
        public string? SubAreaName { get; set; }
        public string HorarioCode { get; set; } = default!;
        public string? HorarioName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
