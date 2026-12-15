using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.AnularDetraccionVenta
{
    /// <summary>
    /// Anula un lote Pendiente (legacy ue_set_btn_eli_bor): borra sus líneas, deja cantidad y total en 0 y el
    /// estado en Anulado. Las facturas quedan libres para otro lote.
    /// </summary>
    public record AnularDetraccionVentaCommand(string Year, string LotNumber) : IRequest<Unit>;
}
