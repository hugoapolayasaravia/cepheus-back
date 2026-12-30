using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Facturacion.Catalogos
{
    /// <summary>
    /// Frecuencia de despacho en minutos entre mixers. Legacy: administracion.dbo.PRO_FRECUENCIA
    /// (COD_FRECUENCIA char(2) -> Code, NUM_FRECUENCIA -> Minutes, codigo_est '05' -> IsActive).
    /// </summary>
    public class FrecuenciaDespacho : IAuditableEntity
    {
        public string Code { get; set; } = default!;
        public int Minutes { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
