using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetCorridaSugerencias;

/// <summary>
/// Resultado de una corrida: cabecera, resumen por método y ABC, y detalle de sugerencias.
/// SoloPendientes (por defecto true) deja las líneas pendientes; SoloConSugerencia deja solo las que piden compra (cantidad &gt; 0).
/// ArticuloCode filtra por un artículo.
/// </summary>
public sealed record GetCorridaSugerenciasQuery(
    string PlantaCode,
    string PeriodCode,
    string NumeroProceso,
    bool SoloPendientes = true,
    bool SoloConSugerencia = false,
    string? ArticuloCode = null) : IRequest<CorridaSugerenciasResponse>;

public sealed record CorridaSugerenciasResponse(
    PlaniCorridaResponse Corrida,
    IReadOnlyList<ResumenSugerenciaResponse> Resumen,
    IReadOnlyList<SugerenciaLineaResponse> Lineas);

public sealed record ResumenSugerenciaResponse(
    string? Metodo,
    string? Abc,
    int NumSugerencias,
    decimal TotalUnidades,
    decimal MontoTotal,
    decimal MontoMin,
    decimal MontoMax);

public sealed record SugerenciaLineaResponse(
    long Id,
    string NumeroOrden,
    string ArticuloCode,
    string ArticuloName,
    string UnidadMedidaCode,
    string? SubFamiliaCode,
    string? Metodo,
    string? Abc,
    string? ProveedorCode,
    string? FabricanteCode,
    decimal StockActual,
    decimal StockTransito,
    decimal StockPrevisto,
    decimal PuntoPedido,
    decimal StockMinimo,
    decimal StockMaximo,
    decimal CantidadSugerida,
    decimal PrecioPromedio,
    decimal ValorSugerido,
    DateTime FechaGeneracion,
    DateTime? FechaEntregaEstimada,
    string Estado,
    string? Motivo,
    string? PedidoCode);
