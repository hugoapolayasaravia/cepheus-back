using Cepheus.Domain.Comun;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>
    /// Asistencia de una persona en un día (legacy: TDias_trabajados). Guarda las marcas originales, las
    /// autorizaciones del día y la entrada y salida ya ajustadas.
    /// </summary>
    public class AsistenciaDia : IAuditableEntity
    {
        public long Id { get; set; }
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public Trabajador Trabajador { get; set; } = default!;
        public DateTime Date { get; set; }

        public TimeSpan? EntryMark { get; set; }              // hr_entrada_tdt
        public TimeSpan? ExitMark { get; set; }               // hr_salida_tdt
        public TimeSpan? EarlyEntryAuthorized { get; set; }   // tolerancia_ae_tdt
        public int LateToleranceMinutes { get; set; }         // tolerancia_de_tdt
        public int OvertimeDiscountMinutes { get; set; }      // dcto_he_tdt
        public bool DiscountLunch { get; set; }               // refrigerio_tdt
        public bool DiscountDinner { get; set; }              // cena_tdt
        public bool ForceScheduledExit { get; set; }          // flg_dcto_hor_extra
        public bool IsRestPermission { get; set; }            // permiso_tdt
        public bool IsCompensated { get; set; }               // flg_horcom_tdt
        public string? MotivoDiaCode { get; set; }            // codigo_tmot_dia

        public TimeSpan? AdjustedEntry { get; set; }          // hr_entrada_frt
        public TimeSpan? AdjustedExit { get; set; }           // hr_salida_frt

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
