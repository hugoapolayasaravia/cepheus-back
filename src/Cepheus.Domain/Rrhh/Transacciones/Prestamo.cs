using Cepheus.Domain.Comun;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>Préstamo a un trabajador; la planilla semanal descuenta sus cuotas.</summary>
    public class Prestamo : IAuditableEntity
    {
        public int Id { get; set; }
        public string TrabajadorCode { get; set; } = default!;
        /// <summary>Correlativo por trabajador (legacy: codigo_mpr).</summary>
        public int Numero { get; set; }
        public string Origen { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }

        public Trabajador? Trabajador { get; set; }
        public ICollection<PrestamoCuota> Cuotas { get; set; } = new List<PrestamoCuota>();

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }

    public class PrestamoCuota : IAuditableEntity
    {
        public int Id { get; set; }
        public int PrestamoId { get; set; }
        public int Numero { get; set; }
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public decimal Monto { get; set; }
        /// <summary>Pagada fuera de planilla: no se descuenta.</summary>
        public bool ACuenta { get; set; }
        /// <summary>La planilla ya la descontó (semana cerrada) o venía cancelada del sistema anterior.</summary>
        public bool Descontada { get; set; }
        /// <summary>Entró en el último cálculo de la planilla; al cerrar la semana pasa a descontada.</summary>
        public bool EnPlanilla { get; set; }

        public Prestamo? Prestamo { get; set; }

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
