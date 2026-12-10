using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GenerarPedido;

/// <summary>
/// Genera UN pedido de la planta con las sugerencias elegidas de una corrida. Cada línea indica la sugerencia y,
/// opcionalmente, una cantidad distinta de la sugerida (el planificador puede ajustarla). Las sugerencias pasan a
/// Procesada y guardan el código del pedido. Los datos de cabecera son los mismos que pide la ventana de Pedidos.
/// La fecha de entrega no puede ser mayor a la fecha del sistema (regla de Pedidos).
/// </summary>
public sealed record GenerarPedidoCommand(
    string PlantaCode,
    string PeriodCode,
    string NumeroProceso,
    string TipoPedidoCode,
    string TipoValeCode,
    string TramiteCode,
    string SubCentroCostoCode,
    string TrabajadorCode,
    string UnidadNegocioCode,
    DateTime FechaEntrega,
    string? Observaciones,
    IReadOnlyList<GenerarPedidoLinea> Lineas) : IRequest<GenerarPedidoResponse>;

public sealed record GenerarPedidoLinea(long SugerenciaId, decimal? Cantidad);

public sealed record GenerarPedidoResponse(
    string PlantaCode,
    string PedidoCode,
    int Lineas,
    decimal Total,
    string Mensaje);
