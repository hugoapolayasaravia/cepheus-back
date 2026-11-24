// Cepheus.Application/Features/Logistica/Transacciones/OrdenCompraDetalles/UpdateOrdenCompraDetalle/UpdateOrdenCompraDetalleCommandHandler.cs
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenCompraDetalles.UpdateOrdenCompraDetalle
{
    public class UpdateOrdenCompraDetalleCommandHandler : IRequestHandler<UpdateOrdenCompraDetalleCommand, OrdenCompraResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateOrdenCompraDetalleCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<OrdenCompraResponse> Handle(UpdateOrdenCompraDetalleCommand request, CancellationToken cancellationToken)
        {
            var plantaCode = request.PlantaCode.Trim().ToUpperInvariant();
            var ordenCode = request.OrdenCompraCode.Trim().ToUpperInvariant();
            var articuloCode = request.ArticuloCode.Trim().ToUpperInvariant();

            var orden = await _uow.Logistica.Transacciones.OrdenesCompra.Query()
                .Include(o => o.Detalles).ThenInclude(d => d.Origenes)
                .FirstOrDefaultAsync(o => o.PlantaCode == plantaCode && o.Code == ordenCode, cancellationToken);

            if (orden is null)
            {
                throw new KeyNotFoundException($"Orden de Compra {plantaCode}/{ordenCode} no encontrada.");
            }

            if (orden.Estado != EstadoOrdenCompra.Pendiente)
            {
                throw new InvalidOperationException($"La Orden de Compra está en estado '{orden.Estado}' y ya no admite modificar líneas.");
            }

            var detalle = orden.Detalles.FirstOrDefault(d => d.ArticuloCode == articuloCode);
            if (detalle is null)
            {
                throw new KeyNotFoundException($"Artículo {articuloCode} no encontrado en la Orden de Compra {plantaCode}/{ordenCode}.");
            }

            // Si la línea viene de pedidos, la cantidad solo puede bajar: lo que se deja de comprar vuelve al pedido
            // (se descuenta de los últimos pedidos tomados). Para comprar más, se agrega desde «Pedidos».
            var pedidoLineasAfectadas = detalle.Origenes.Select(o => (o.PlantaCode, o.PedidoCode, o.PedidoItemNumber)).ToList();
            if (detalle.Origenes.Count > 0 && request.CantidadArticulo != detalle.CantidadArticulo)
            {
                var diferencia = detalle.CantidadArticulo - request.CantidadArticulo;
                if (diferencia < 0)
                {
                    throw new InvalidOperationException("La cantidad no puede superar lo tomado de los pedidos. Para comprar más, elimine la línea y vuelva a elegirla desde «Pedidos».");
                }

                var porQuitar = diferencia;
                var origenes = detalle.Origenes.OrderByDescending(o => o.PedidoCode).ThenByDescending(o => o.PedidoItemNumber).ToList();
                foreach (var origen in origenes)
                {
                    if (porQuitar <= 0) break;
                    var quitar = Math.Min(origen.CantidadTomada, porQuitar);
                    origen.CantidadTomada -= quitar;
                    porQuitar -= quitar;
                    if (origen.CantidadTomada <= 0)
                    {
                        detalle.Origenes.Remove(origen);
                        _uow.Logistica.Transacciones.OrdenCompraPedidoOrigenes.Remove(origen);
                    }
                }
            }

            detalle.CantidadArticulo = request.CantidadArticulo;
            detalle.PrecioArticulo = request.PrecioArticulo;
            detalle.DescuentoArticulo = request.DescuentoArticulo;
            detalle.TotalArticulo = OrdenCompraTotalsCalculator.CalculateLineTotal(request.CantidadArticulo, request.PrecioArticulo, request.DescuentoArticulo);

            await OrdenCompraTotalsCalculator.RecalculateAsync(_uow, orden, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            if (pedidoLineasAfectadas.Count > 0)
            {
                // Ya guardados los orígenes, se recalcula lo que cada pedido tiene «en compra».
                await OrdenCompraTotalsCalculator.RecalculatePedidoCantidadEnCompraAsync(_uow, pedidoLineasAfectadas, cancellationToken);
                await _uow.SaveChangesAsync(cancellationToken);
            }

            return OrdenCompraMapper.Map(orden);
        }
    }
}
