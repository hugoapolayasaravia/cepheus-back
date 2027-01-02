using Cepheus.Domain.Comun;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>
    /// Gratificación de julio o diciembre de un tipo de trabajador (legacy: PER_GRATIFICACION). La planilla de ese mes
    /// la toma como la variable GTF.
    /// </summary>
    public class Gratificacion : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }

        /// <summary>Mes de pago: 07 o 12.</summary>
        public string Month { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;

        /// <summary>Periodo con el que se cuentan los meses laborados.</summary>
        public DateTime LaborDesde { get; set; }
        public DateTime LaborHasta { get; set; }

        public ICollection<GratificacionDetalle> Detalles { get; set; } = new List<GratificacionDetalle>();

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }

    public class GratificacionDetalle
    {
        public long Id { get; set; }
        public int GratificacionId { get; set; }
        public Gratificacion Gratificacion { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public Trabajador Trabajador { get; set; } = default!;

        public decimal SueldoBasico { get; set; }
        public decimal AsignacionFamiliar { get; set; }

        /// <summary>Promedios de horas extra, comisiones y bonificaciones del semestre.</summary>
        public decimal Promedios { get; set; }

        /// <summary>Remuneración computable según la fórmula.</summary>
        public decimal Base { get; set; }
        public int Meses { get; set; }
        public int Dias { get; set; }
        public decimal Importe { get; set; }
    }
}
