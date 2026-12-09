using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetDetalleCalculo;

/// <summary>Cómo se calculó un artículo dentro de una corrida (consumo, lead time, punto de pedido, stocks y motivo).</summary>
public sealed record GetDetalleCalculoQuery(string PlantaCode, string PeriodCode, string NumeroProceso, string ArticuloCode)
    : IRequest<DetalleCalculoResponse>;

public sealed record DetalleCalculoResponse(
    string ArticuloCode,
    string ArticuloName,
    string? Metodo,
    string? Abc,
    decimal ConsumoPromedio,
    decimal ConsumoDiario,
    decimal LeadTime,
    decimal StockSeguridad,
    decimal PuntoPedido,
    decimal StockMinimo,
    decimal StockMaximo,
    decimal StockActual,
    decimal StockTransito,
    decimal StockPrevisto,
    decimal CantidadSugerida,
    decimal PrecioPromedio,
    decimal ValorSugerido,
    bool Disparo,
    string? Motivo);
