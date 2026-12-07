using Cepheus.Application.Comun.Interfaces.UnitOfWork;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.Common;

/// <summary>Completa la respuesta del pedido con lo recibido por línea (lo entregado por las OC que lo atienden).</summary>
public static class PedidoEntregaReader
{
    public static async Task<PedidoResponse> CompletarAsync(IUnitOfWork uow, PedidoResponse respuesta, CancellationToken ct)
    {
        if (respuesta.Detalles.Count == 0) return respuesta;

        var entregadas = await PedidoEntregaSync.CargarEntregadasAsync(
            uow, respuesta.PlantaCode, new[] { respuesta.Code }, incluirCambiosPendientes: false, ct);

        foreach (var d in respuesta.Detalles)
            d.CantidadEntregada = entregadas.TryGetValue((respuesta.Code, d.ItemNumber), out var e) ? e : 0m;

        return respuesta;
    }
}
