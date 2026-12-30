using Cepheus.Domain.Comun;
using Cepheus.Domain.Facturacion.Enum;

namespace Cepheus.Domain.Facturacion.Transacciones
{
    /// <summary>
    /// Tiempos de la bomba de una programación de Concreto. Legacy: administracion.dbo.THorasBomba
    /// (Codigo_Pro -> ProgramacionCode, Turno_Bom -> Turn, SalPla_bom, LleObr_bom, InsObr_bom (instalación),
    /// FinIns_bom, Inicio_bom (bombeo), Fin_bom, IniDes_bom (desinstalación), FinDes_bom, SalObr_bom, LlePla_bom).
    /// </summary>
    public class ProgramacionConcretoTiemposBomba : IAuditableEntity
    {
        public string ProgramacionCode { get; set; } = default!;
        public ProgramacionConcreto Programacion { get; set; } = default!;

        public TurnoDespacho Turn { get; set; }

        public TimeOnly? PlantDeparture { get; set; }
        public TimeOnly? WorkArrival { get; set; }
        public TimeOnly? SetupStart { get; set; }
        public TimeOnly? SetupEnd { get; set; }
        public TimeOnly? PumpingStart { get; set; }
        public TimeOnly? PumpingEnd { get; set; }
        public TimeOnly? TeardownStart { get; set; }
        public TimeOnly? TeardownEnd { get; set; }
        public TimeOnly? WorkDeparture { get; set; }
        public TimeOnly? PlantArrival { get; set; }

        public string? Observations { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
