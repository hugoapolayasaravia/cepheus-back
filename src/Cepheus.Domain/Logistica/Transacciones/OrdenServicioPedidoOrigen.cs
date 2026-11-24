// Cepheus.Domain/Logistica/Transacciones/OrdenServicioPedidoOrigen.cs
using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Logistica.Transacciones
{
    /// <summary>
    /// Vínculo a nivel de línea entre una Orden de Servicio y la línea de Requisición (Pedido) que la originó.
    /// Mismo patrón que OrdenCompraPedidoOrigen. Legacy: fg_generaoservicio (tabla PedidoVarios) guardaba el pedido en
    /// MOrdenServicioDetI.Codigo_Ped y pasaba la línea y la cabecera del pedido a En compra (16 / 17).
    /// La cantidad de la línea del pedido tomada por OS cuenta para CantidadEnCompra junto con la de las OC.
    /// </summary>
    public class OrdenServicioPedidoOrigen : IAuditableEntity
    {
        public string PlantaCode { get; set; } = default!;
        public string OrdenServicioCode { get; set; } = default!;
        public int OrdenServicioItemNumber { get; set; }
        public OrdenServicioDetalle OrdenServicioDetalle { get; set; } = default!;

        public string PedidoCode { get; set; } = default!;
        public int PedidoItemNumber { get; set; }
        public PedidoDetalle PedidoDetalle { get; set; } = default!;

        public decimal CantidadTomada { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public byte[] RowVersion { get; set; } = default!;
    }
}
