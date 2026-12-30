using Cepheus.Domain.Comun;
using Cepheus.Domain.Rrhh.Maestros;

namespace Cepheus.Domain.Rrhh.Transacciones
{
    /// <summary>Planilla procesada de una persona en una semana, con los datos usados al calcular.</summary>
    public class PlanillaTrabajador : IAuditableEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string TrabajadorCode { get; set; } = default!;
        public Trabajador Trabajador { get; set; } = default!;
        public string TipoTrabajadorCode { get; set; } = default!;

        public decimal SueldoBasico { get; set; }
        public string? AfpCode { get; set; }

        // Horas con las que se calculó (el tareo puede cambiar después).
        public decimal HorasOrdinarias { get; set; }
        public decimal Horas25 { get; set; }
        public decimal Horas35 { get; set; }
        public decimal Horas40 { get; set; }
        public decimal HorasDescanso { get; set; }

        public decimal TotalIngresos { get; set; }
        public decimal TotalDescuentos { get; set; }
        public decimal TotalAportes { get; set; }
        public decimal Neto { get; set; }

        /// <summary>Ingresos afectos a quinta categoría del periodo (base para los meses siguientes).</summary>
        public decimal AfectoQuinta { get; set; }

        public ICollection<PlanillaLinea> Lineas { get; set; } = new List<PlanillaLinea>();

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }

    public class PlanillaLinea
    {
        public long Id { get; set; }
        public int PlanillaTrabajadorId { get; set; }
        public string ConceptoCode { get; set; } = default!;
        public decimal Amount { get; set; }
    }
}
