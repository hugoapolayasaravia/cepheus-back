namespace Cepheus.Application.Features.Rrhh.Catalogos.Horarios.Common
{
    public class HorarioResponse
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string ScheduleType { get; set; } = default!;
        public bool HasMeals { get; set; }
        public string? TopeHorasOrdinariasCode { get; set; }
        public string? TopeHorasOrdinariasName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}