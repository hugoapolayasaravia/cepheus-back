// Cepheus.Application/Features/Logistica/Transacciones/OrdenCompraDetalles/UpdateOrdenCompraDetalle/UpdateOrdenCompraDetalleCommand.cs
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenCompraDetalles.UpdateOrdenCompraDetalle
{
    /// <summary>Modifica cantidad, precio y descuento de una línea de una orden de compra Pendiente.</summary>
    public record UpdateOrdenCompraDetalleCommand(
        string PlantaCode,
        string OrdenCompraCode,
        string ArticuloCode,
        decimal CantidadArticulo,
        decimal PrecioArticulo,
        decimal DescuentoArticulo
    ) : IRequest<OrdenCompraResponse>;
}
