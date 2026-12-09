using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.EjecutarCorrida;

/// <summary>
/// Ejecuta una corrida de planificación de compras. PeriodCode vacío = el período siguiente al último cierre de la planta;
/// FechaCierre vacía = último día del mes anterior al período. Metodo (lista "CPM,STM", o vacío) reemplaza al del filtro;
/// FactorColchon vacío usa el parámetro FACTOR_COLCHON_DEFAULT.
/// </summary>
public sealed record EjecutarCorridaCommand(
    string PlantaCode,
    string? PeriodCode,
    DateTime? FechaCierre,
    int FiltroId,
    string? Metodo,
    decimal? FactorColchon) : IRequest<EjecutarCorridaResponse>;

public sealed record EjecutarCorridaResponse(
    int CorridaId,
    string PlantaCode,
    string PeriodCode,
    string NumeroProceso,
    int ArticulosProcesados,
    int ArticulosConSugerencia,
    int LineasSugeridas,
    decimal ImporteTotalSugerido,
    int DuracionSegundos,
    string Mensaje);
