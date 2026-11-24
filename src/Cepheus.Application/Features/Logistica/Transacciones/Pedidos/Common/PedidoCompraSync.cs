// Cepheus.Application/Features/Logistica/Transacciones/Pedidos/Common/PedidoCompraSync.cs
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.Common;

/// <summary>
/// Mantiene la cantidad atendida (CantidadEnCompra) y los estados de la requisición cuando una Orden de Servicio toma
/// (o suelta) líneas del pedido. Legacy: fg_generaoservicio / fg_generaocompra actualizaban MPedidoDet y MPedidoRes a
/// 16 (En compra) o 17 (Compra parcial).
///
/// CantidadEnCompra = cantidades tomadas por Órdenes de Compra + por Órdenes de Servicio no anuladas.
/// </summary>
public static class PedidoCompraSync
{
    /// <summary>Cantidad de una línea de pedido tomada por Órdenes de Servicio no anuladas.</summary>
    public static async Task<decimal> SumaOrdenesServicioAsync(
        IUnitOfWork uow, string planta, string pedido, int item,
        string? excluirOrdenServicio, int? excluirItem, CancellationToken ct)
    {
        var q = uow.Logistica.Transacciones.OrdenServicioPedidoOrigenes.Query()
            .Where(o => o.PlantaCode == planta && o.PedidoCode == pedido && o.PedidoItemNumber == item
                        && o.OrdenServicioDetalle.OrdenServicio.Estado != EstadoOrdenServicio.Anulado);

        if (excluirOrdenServicio is not null)
        {
            var os = excluirOrdenServicio;
            var it = excluirItem;
            q = q.Where(o => !(o.OrdenServicioCode == os && (it == null || o.OrdenServicioItemNumber == it)));
        }

        return await q.SumAsync(o => (decimal?)o.CantidadTomada, ct) ?? 0m;
    }

    /// <summary>
    /// Recalcula cantidad, estado de la línea y estado de la cabecera de los pedidos afectados.
    /// <paramref name="adicional"/>: cantidades de la OS que se está creando (aún no guardadas).
    /// <paramref name="excluirOrdenServicio"/> / <paramref name="excluirItem"/>: origen que se está anulando o borrando.
    /// <paramref name="marcarCompra"/>: al crear, deja constancia de quién y cuándo compró y el documento/proveedor.
    /// </summary>
    public static async Task ApplyAsync(
        IUnitOfWork uow,
        string planta,
        IReadOnlyCollection<(string Pedido, int Item)> lineas,
        IReadOnlyDictionary<(string Pedido, int Item), decimal>? adicional,
        string? excluirOrdenServicio,
        int? excluirItem,
        (string Documento, string Proveedor, string? Usuario)? marcarCompra,
        CancellationToken ct)
    {
        var pedidos = new HashSet<string>();

        foreach (var (pedidoCode, item) in lineas.Distinct())
        {
            var det = await uow.Logistica.Transacciones.PedidoDetalles.Query()
                .FirstOrDefaultAsync(d => d.PlantaCode == planta && d.PedidoCode == pedidoCode && d.ItemNumber == item, ct);
            if (det is null) continue;

            var porOc = await uow.Logistica.Transacciones.OrdenCompraPedidoOrigenes.Query()
                .Where(o => o.PlantaCode == planta && o.PedidoCode == pedidoCode && o.PedidoItemNumber == item)
                .SumAsync(o => (decimal?)o.CantidadTomada, ct) ?? 0m;
            var porOs = await SumaOrdenesServicioAsync(uow, planta, pedidoCode, item, excluirOrdenServicio, excluirItem, ct);
            var nueva = adicional is not null && adicional.TryGetValue((pedidoCode, item), out var a) ? a : 0m;

            det.CantidadEnCompra = porOc + porOs + nueva;

            if (det.EstadoPedidoDetalle != EstadoPedidoDetalle.Anulado)
            {
                det.EstadoPedidoDetalle =
                    det.CantidadEnCompra <= 0 ? EstadoPedidoDetalle.Pendiente
                    : det.CantidadEnCompra >= det.CantidadArticulo ? EstadoPedidoDetalle.EnCompra
                    : EstadoPedidoDetalle.CompraParcial;
            }

            if (marcarCompra is { } m && nueva > 0)
            {
                det.OrdenCompraCode = m.Documento; // legacy: MPedidoDet.Codigo_Com guarda el n.º de OC u OS
                det.ProveedorCode = m.Proveedor;
            }

            uow.Logistica.Transacciones.PedidoDetalles.Update(det);
            pedidos.Add(pedidoCode);
        }

        foreach (var pedidoCode in pedidos)
        {
            var pedido = await uow.Logistica.Transacciones.Pedidos.Query()
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.PlantaCode == planta && p.Code == pedidoCode, ct);
            if (pedido is null) continue;

            if (pedido.EstadoPedido is EstadoPedido.Aprobado or EstadoPedido.EnCompra or EstadoPedido.CompraParcial)
            {
                var vivas = pedido.Detalles.Where(d => d.EstadoPedidoDetalle != EstadoPedidoDetalle.Anulado).ToList();
                var completa = vivas.Count > 0 && vivas.All(d => d.CantidadEnCompra >= d.CantidadArticulo);
                var algo = vivas.Any(d => d.CantidadEnCompra > 0);

                pedido.EstadoPedido = completa ? EstadoPedido.EnCompra : algo ? EstadoPedido.CompraParcial : EstadoPedido.Aprobado;
            }

            if (marcarCompra is { } mc)
            {
                pedido.CompradoPor = mc.Usuario;
                pedido.FechaCompra = DateTime.Now;
            }

            uow.Logistica.Transacciones.Pedidos.Update(pedido);
        }
    }
}
