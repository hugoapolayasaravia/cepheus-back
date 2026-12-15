using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.AddDetraccionVentaDocumento
{
    /// <summary>
    /// Agrega a mano una factura a un lote Pendiente (legacy w_reg_fac_detracciones_det, acción 'A'). El importe es
    /// el porcentaje del lote sobre el total de la factura, salvo que se indique otro.
    /// </summary>
    public record AddDetraccionVentaDocumentoCommand(
        string Year,
        string LotNumber,
        string DocumentNumber,
        decimal? Amount
    ) : IRequest<DetraccionVentaResponse>;
}
