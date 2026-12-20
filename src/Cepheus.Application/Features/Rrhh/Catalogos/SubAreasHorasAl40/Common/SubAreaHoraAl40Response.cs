namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.Common
{
    public class SubAreaHoraAl40Response
    {
        public int Id { get; set; }
        public string SubAreaCode { get; set; } = default!;
        public string? SubAreaName { get; set; }
        public string StartTime { get; set; } = default!;
        public string? EndTime { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
