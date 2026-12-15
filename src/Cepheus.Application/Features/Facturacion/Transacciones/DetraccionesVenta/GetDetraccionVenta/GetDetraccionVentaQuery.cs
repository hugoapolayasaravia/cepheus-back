using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GetDetraccionVenta
{
    /// <summary>Lote con sus facturas (legacy dw_cab_detraccion + dw_det_detraccion).</summary>
    public record GetDetraccionVentaQuery(string Year, string LotNumber) : IRequest<DetraccionVentaResponse>;
}
