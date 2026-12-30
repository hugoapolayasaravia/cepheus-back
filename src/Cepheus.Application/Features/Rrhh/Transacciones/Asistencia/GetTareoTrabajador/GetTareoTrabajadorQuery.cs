using MediatR;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.GetTareoTrabajador
{
    public record GetTareoTrabajadorQuery(int Year, string WeekCode, string TrabajadorCode) : IRequest<TareoTrabajadorDto>;

    public class TareoDiaDto
    {
        public DateTime Date { get; set; }
        public int WeekDay { get; set; }
        public bool IsHoliday { get; set; }
        public bool IsScheduledRest { get; set; }
        public string? ScheduledEntry { get; set; }
        public string? ScheduledExit { get; set; }
        public bool Registrado { get; set; }
        public string? EntryMark { get; set; }
        public string? ExitMark { get; set; }
        public string? EarlyEntryAuthorized { get; set; }
        public int LateToleranceMinutes { get; set; }
        public int OvertimeDiscountMinutes { get; set; }
        public bool DiscountLunch { get; set; }
        public bool DiscountDinner { get; set; }
        public bool ForceScheduledExit { get; set; }
        public bool IsRestPermission { get; set; }
        public bool IsCompensated { get; set; }
        public string? MotivoDiaCode { get; set; }
        public string? AdjustedEntry { get; set; }
        public string? AdjustedExit { get; set; }
        /// <summary>Base64 del RowVersion; vacío si el día aún no existe.</summary>
        public string? RowVersion { get; set; }
    }

    public class TareoTotalesDto
    {
        public decimal OrdinaryHours { get; set; }
        public decimal Overtime25Hours { get; set; }
        public decimal Overtime35Hours { get; set; }
        public decimal Overtime40Hours { get; set; }
        public decimal RestHolidayHours { get; set; }
        public decimal CompensatedHours { get; set; }
        public int DaysWorked { get; set; }
        public decimal Dominical { get; set; }
    }

    public class TareoTrabajadorDto
    {
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public string HorarioCode { get; set; } = default!;
        public string HorarioName { get; set; } = default!;
        public bool HorasExtras { get; set; }
        public bool Al40 { get; set; }
        public List<TareoDiaDto> Dias { get; set; } = new();
        public TareoTotalesDto? Totales { get; set; }
    }
}
