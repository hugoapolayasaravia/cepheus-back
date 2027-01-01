using Cepheus.Domain.Comun;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>Provisión de beneficios sociales (CTS, vacaciones y gratificación) de un mes y tipo de trabajador.</summary>
    public class ProvisionBeneficio : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string Month { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;

        /// <summary>Código del asiento contable de la provisión; vacío si no se generó.</summary>
        public string? AsientoContable { get; set; }

        public ICollection<ProvisionBeneficioDetalle> Detalles { get; set; } = new List<ProvisionBeneficioDetalle>();

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }

    public class ProvisionBeneficioDetalle
    {
        public long Id { get; set; }
        public int ProvisionBeneficioId { get; set; }
        public ProvisionBeneficio ProvisionBeneficio { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public Trabajador Trabajador { get; set; } = default!;

        public decimal SueldoBasico { get; set; }

        /// <summary>Comisiones, asignación familiar, bonificaciones y horas extra pagadas en el mes.</summary>
        public decimal OtrosIngresos { get; set; }
        public decimal Guardias { get; set; }

        public decimal Cts { get; set; }
        public decimal Vacaciones { get; set; }
        public decimal Gratificacion { get; set; }
        public decimal Total { get; set; }
    }
}
