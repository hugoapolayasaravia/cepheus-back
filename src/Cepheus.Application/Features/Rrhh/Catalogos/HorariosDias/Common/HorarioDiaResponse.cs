namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.Common
{
    public class HorarioDiaResponse
    {
        public int Id { get; set; }
        public string HorarioCode { get; set; } = default!;
        public string? HorarioName { get; set; }
        public int WeekDay { get; set; }
        public bool IsRestDay { get; set; }
        public string? EntryTime { get; set; }
        public string? ExitTime { get; set; }
        public string? LunchStart { get; set; }
        public string? LunchEnd { get; set; }
        public string? DinnerStart { get; set; }
        public string? DinnerEnd { get; set; }
        public int ToleranceMinutes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
