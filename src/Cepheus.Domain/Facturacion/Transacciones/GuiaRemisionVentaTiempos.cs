using Cepheus.Domain.Comun;
using Cepheus.Domain.Facturacion.Enum;

namespace Cepheus.Domain.Facturacion.Transacciones
{
    /// <summary>
    /// Tiempos del mixer de una guía de remisión. Legacy: administracion.dbo.THorasConcreto
    /// (Numero_gve -> GuiaNumber, SalPla_mix -> PlantDeparture, LleObr_mix -> WorkArrival, Inicio_mix -> PourStart,
    /// Fin_mix -> PourEnd, SalObr_mix -> WorkDeparture, LLePLa_mix -> PlantArrival, Observaciones_mix -> Observations,
    /// Numero_gveReg -> ReferenceGuiaNumber, IND_TURNO -> Turn).
    /// Las horas se guardan como hora real (en el legacy eran texto "hh:mm"; "00:00"/vacío = sin dato = null).
    /// </summary>
    public class GuiaRemisionVentaTiempos : IAuditableEntity
    {
        public string GuiaNumber { get; set; } = default!;
        public GuiaRemisionVenta Guia { get; set; } = default!;

        public TurnoDespacho Turn { get; set; }

        public TimeOnly? PlantDeparture { get; set; }
        public TimeOnly? WorkArrival { get; set; }
        public TimeOnly? PourStart { get; set; }
        public TimeOnly? PourEnd { get; set; }
        public TimeOnly? WorkDeparture { get; set; }
        public TimeOnly? PlantArrival { get; set; }

        public string? Observations { get; set; }

        /// <summary>Guía de referencia: si existe, los tiempos no se registran (el legacy los deja en 00:00).</summary>
        public string? ReferenceGuiaNumber { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
