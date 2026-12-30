using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Facturacion.Catalogos
{
    /// <summary>
    /// Tipo de bomba de concreto (01 Estacionaria, 02 Pluma largo alcance, 03 mediano, 04 corto).
    /// Legacy: administracion.dbo.TTipoBomba (Codigo_tbo, Nombre_tbo).
    /// </summary>
    public class TipoBomba : IAuditableEntity
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public bool IsActive { get; set; } = true;

        public ICollection<BombaConcreto> Bombas { get; set; } = new List<BombaConcreto>();

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }

    /// <summary>Bomba concreta (E201, 2002, ...). Legacy: administracion.dbo.TTipoBomba_Bomba (Codigo_tbo, Bomba).</summary>
    public class BombaConcreto : IAuditableEntity
    {
        public string Code { get; set; } = default!;
        public string TipoBombaCode { get; set; } = default!;
        public TipoBomba TipoBomba { get; set; } = default!;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
