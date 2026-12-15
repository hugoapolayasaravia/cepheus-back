using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.UpdateDetraccionVentaDocumento
{
    /// <summary>Cambia el importe de la detracción de una línea de un lote Pendiente (legacy w_reg_fac_detracciones_det, acción 'M').</summary>
    public record UpdateDetraccionVentaDocumentoCommand(
        string Year,
        string LotNumber,
        int Line,
        decimal Amount
    ) : IRequest<DetraccionVentaResponse>;
}
