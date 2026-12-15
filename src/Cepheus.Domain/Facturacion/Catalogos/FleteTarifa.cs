using Cepheus.Domain.Comun;
using Cepheus.Domain.Comunes;

namespace Cepheus.Domain.Facturacion.Catalogos
{
    /// <summary>
    /// Tarifa de flete por planta y producto (legacy: dbo.DFletes). La usa el módulo de Compras para valorizar
    /// las guías de transportistas (legacy fn_fletes). Todo en soles (se omite codigo_mon).
    ///
    /// Mapeo de columnas legacy -> propiedades:
    ///   codigo_fle -> FleteCode (FK Flete, parte de la PK)
    ///   codigo_pla -> PlantaCode (FK Comunes.Planta, parte de la PK)
    ///   codigo_tpr + codigo_prd -> ProductoTipoCode + ProductoCode (FK Producto, parte de la PK)
    ///   codigo_tra -> TransportistaCode (parte de la PK; "0000" = tarifa general, sin transportista)
    ///   monto -> Amount
    /// </summary>
    public class FleteTarifa : IAuditableEntity
    {
        /// <summary>Transportista que representa la tarifa general (legacy '0000').</summary>
        public const string TransportistaGeneral = "0000";

        public string FleteCode { get; set; } = default!;
        public Flete Flete { get; set; } = default!;

        public string PlantaCode { get; set; } = default!;
        public Planta Planta { get; set; } = default!;

        public string ProductoTipoCode { get; set; } = default!;
        public string ProductoCode { get; set; } = default!;
        public Maestros.Producto Producto { get; set; } = default!;

        public string TransportistaCode { get; set; } = TransportistaGeneral;

        public decimal Amount { get; set; }

        // Auditoría (IAuditableEntity)
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        // Concurrencia optimista
        public byte[] RowVersion { get; set; } = default!;
    }
}
