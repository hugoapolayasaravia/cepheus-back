using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GenerarCorrelativosDetraccionVenta
{
    /// <summary>
    /// Crea los correlativos de un lote Procesado (legacy ue_correlativo / dw_cor_detraccion): guarda la fecha de pago
    /// del lote y a cada factura le asigna, en orden de línea, un documento de banco consecutivo desde
    /// <c>FirstDocument</c> (legacy documento_bco) y el importe de su detracción (monto_bco).
    /// </summary>
    public record GenerarCorrelativosDetraccionVentaCommand(
        string Year,
        string LotNumber,
        DateTime PaymentDate,
        string FirstDocument
    ) : IRequest<DetraccionVentaResponse>;
}
