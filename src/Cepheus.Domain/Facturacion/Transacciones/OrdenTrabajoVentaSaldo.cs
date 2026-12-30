using Cepheus.Domain.Comun;

namespace Cepheus.Domain.Facturacion.Transacciones
{
    /// <summary>
    /// Saldo generado al crear una OT de tipo Saldo desde una programación (legacy: programacion.dbo.Saldos,
    /// SP ges_sp_AgregaOrdenTrabajoSaldo; solo líneas de concreto, tipo de producto 01).
    /// OriginCode = OT original (pedido_original); SaldoOrdenTrabajoCode = la OT de saldo creada.
    /// El acumulado por OT original (suma de Quantity) se compara con ControlVentas.BalanceLimit (TOPE_SALDO).
    /// </summary>
    public class OrdenTrabajoVentaSaldo : IAuditableEntity
    {
        public long Id { get; set; }

        public string OriginCode { get; set; } = default!;
        public string SaldoOrdenTrabajoCode { get; set; } = default!;
        public string? ProgramacionCode { get; set; }

        public string ProductoTipoCode { get; set; } = default!;
        public string ProductoCode { get; set; } = default!;
        public decimal Quantity { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }
}
