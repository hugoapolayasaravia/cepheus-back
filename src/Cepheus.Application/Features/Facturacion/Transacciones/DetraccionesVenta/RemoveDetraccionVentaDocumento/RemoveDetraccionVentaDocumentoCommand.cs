using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.RemoveDetraccionVentaDocumento
{
    /// <summary>Quita una factura de un lote Pendiente y recalcula cantidad y total (legacy ue_eli_lin_det).</summary>
    public record RemoveDetraccionVentaDocumentoCommand(string Year, string LotNumber, int Line) : IRequest<DetraccionVentaResponse>;
}
