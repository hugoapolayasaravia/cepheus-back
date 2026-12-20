namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.Common
{
    public class SubAreaRefrigerioResponse
    {
        public int Id { get; set; }
        public string SubAreaCode { get; set; } = default!;
        public string? SubAreaName { get; set; }
        public string TipoTrabajadorCode { get; set; } = default!;
        public string? TipoTrabajadorName { get; set; }
        public bool HasLunch { get; set; }
        public int LunchMinutes { get; set; }
        public bool HasDinner { get; set; }
        public int DinnerMinutes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
