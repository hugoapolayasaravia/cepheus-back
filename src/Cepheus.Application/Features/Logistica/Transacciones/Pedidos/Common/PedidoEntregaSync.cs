using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.Common;

/// <summary>
/// Estado del pedido según lo recibido por notas de ingreso de las órdenes de compra que lo atienden.
/// Mismo criterio que la Orden de Compra (NotaIngresoOrdenCompraUpdater.RecalculateEstado):
///   - todas las líneas recibidas completas -> Cerrado;
///   - algo recibido                        -> Entrega Parcial;
///   - nada recibido (se anuló lo recibido) -> vuelve a su estado de compra (En Compra / Compra Parcial / Aprobado).
/// Lo recibido por línea es la suma de lo entregado en los orígenes (OrdenCompraPedidoOrigen) de OC no anuladas.
/// No ejecuta SaveChanges: se llama antes del guardado de la nota de ingreso para que todo sea una sola transacción.
/// </summary>
public static class PedidoEntregaSync
{
    /// <summary>Estados del circuito de compra en los que tiene sentido evaluar la entrega.</summary>
    private static readonly EstadoPedido[] EnCircuito =
    {
        EstadoPedido.EnCompra, EstadoPedido.CompraParcial, EstadoPedido.Comprado, EstadoPedido.EntregaParcial, EstadoPedido.Cerrado
    };

    public static bool EstaEnCircuito(EstadoPedido estado) => EnCircuito.Contains(estado);

    /// <summary>
    /// Lo entregado por (pedido, línea). Con <paramref name="incluirCambiosPendientes"/> la consulta trae las entidades
    /// con seguimiento: los orígenes que la nota de ingreso ya modificó en memoria (sin guardar) aportan su valor nuevo.
    /// </summary>
    public static async Task<Dictionary<(string Pedido, int Item), decimal>> CargarEntregadasAsync(
        IUnitOfWork uow,
        string plantaCode,
        IReadOnlyCollection<string> pedidoCodes,
        bool incluirCambiosPendientes,
        CancellationToken ct)
    {
        var pedidos = pedidoCodes.ToList();

        var origenes = uow.Logistica.Transacciones.OrdenesCompra.Query()
            .Where(oc => oc.PlantaCode == plantaCode && oc.Estado != EstadoOrdenCompra.Anulado)
            .SelectMany(oc => oc.Detalles)
            .SelectMany(d => d.Origenes)
            .Where(o => pedidos.Contains(o.PedidoCode));

        if (incluirCambiosPendientes)
        {
            var lista = await origenes.ToListAsync(ct);
            return lista
                .GroupBy(o => (o.PedidoCode, o.PedidoItemNumber))
                .ToDictionary(g => g.Key, g => g.Sum(x => x.CantidadEntregada));
        }

        var filas = await origenes
            .AsNoTracking()
            .GroupBy(o => new { o.PedidoCode, o.PedidoItemNumber })
            .Select(g => new { g.Key.PedidoCode, g.Key.PedidoItemNumber, Entregada = g.Sum(x => x.CantidadEntregada) })
            .ToListAsync(ct);

        return filas.ToDictionary(f => (f.PedidoCode, f.PedidoItemNumber), f => f.Entregada);
    }

    /// <summary>
    /// Recalcula el estado de los pedidos indicados de la planta (los de las líneas de la nota de ingreso).
    /// Sin pedidos o sin cambios no hace nada.
    /// </summary>
    public static async Task RecalcularAsync(
        IUnitOfWork uow,
        string plantaCode,
        IEnumerable<string?> pedidoCodes,
        CancellationToken ct)
    {
        var codes = pedidoCodes
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c!.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();
        if (codes.Count == 0) return;

        var entregadas = await CargarEntregadasAsync(uow, plantaCode, codes, incluirCambiosPendientes: true, ct);

        var pedidos = await uow.Logistica.Transacciones.Pedidos.Query()
            .Include(p => p.Detalles)
            .Where(p => p.PlantaCode == plantaCode && codes.Contains(p.Code))
            .ToListAsync(ct);

        foreach (var pedido in pedidos)
            Evaluar(pedido, entregadas);
    }

    /// <summary>Aplica la regla de estado a un pedido con las entregas dadas. Devuelve true si el estado cambió.</summary>
    public static bool Evaluar(Pedido pedido, IReadOnlyDictionary<(string Pedido, int Item), decimal> entregadas)
    {
        if (!EstaEnCircuito(pedido.EstadoPedido)) return false;

        var vivas = pedido.Detalles.Where(d => d.EstadoPedidoDetalle != EstadoPedidoDetalle.Anulado).ToList();
        if (vivas.Count == 0) return false;

        decimal Entregada(PedidoDetalle d) => entregadas.TryGetValue((pedido.Code, d.ItemNumber), out var e) ? e : 0m;

        var completa = vivas.All(d => Entregada(d) >= d.CantidadArticulo);
        var algo = vivas.Any(d => Entregada(d) > 0);

        var nuevo = pedido.EstadoPedido;
        if (completa)
        {
            nuevo = EstadoPedido.Cerrado;
        }
        else if (algo)
        {
            nuevo = EstadoPedido.EntregaParcial;
        }
        else if (pedido.EstadoPedido is EstadoPedido.EntregaParcial or EstadoPedido.Cerrado)
        {
            // Se anuló lo recibido: el pedido vuelve a su estado según lo que está en compra (igual que PedidoCompraSync).
            var compraCompleta = vivas.All(d => d.CantidadEnCompra >= d.CantidadArticulo);
            var compraAlgo = vivas.Any(d => d.CantidadEnCompra > 0);
            nuevo = compraCompleta ? EstadoPedido.EnCompra : compraAlgo ? EstadoPedido.CompraParcial : EstadoPedido.Aprobado;
        }

        if (nuevo == pedido.EstadoPedido) return false;
        pedido.EstadoPedido = nuevo;
        return true;
    }
}
