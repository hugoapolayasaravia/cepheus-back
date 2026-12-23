using Cepheus.Domain.Comun;
using Cepheus.Domain.Facturacion.Enum;

namespace Cepheus.Domain.Facturacion.Transacciones
{
    /// <summary>
    /// Acción de seguimiento comercial de una cotización (pestaña "Acciones"; legacy CotizacionAcciones).
    /// Se registra a mano (llamar al cliente, enviar planos, etc.) o de forma automática
    /// (envío de correo, aprobación automática).
    /// </summary>
    public class CotizacionAccion : IAuditableEntity
    {
        public string NegocioCode { get; set; } = default!;
        public string Year { get; set; } = default!;
        public string Month { get; set; } = default!;
        public string Code { get; set; } = default!;
        public Cotizacion Cotizacion { get; set; } = default!;

        /// <summary>Correlativo de la acción dentro de la cotización (legacy: clave, identity).</summary>
        public int Sequence { get; set; }

        public string Description { get; set; } = default!;
        public DateTime ActionDate { get; set; }

        /// <summary>Login del usuario que registró la acción.</summary>
        public string UserLogin { get; set; } = default!;

        public EstadoAccionCotizacion Status { get; set; } = EstadoAccionCotizacion.Generada;

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
