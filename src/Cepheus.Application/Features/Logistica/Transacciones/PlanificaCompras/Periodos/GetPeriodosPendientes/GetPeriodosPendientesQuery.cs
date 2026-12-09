using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Periodos.GetPeriodosPendientes;

/// <summary>
/// Períodos que se pueden planificar en una planta: el siguiente al último cierre, si todavía no tiene corrida
/// (para el método indicado, o para cualquiera si Metodo es vacío / TODOS). Devuelve 0 o 1 elemento (igual que el legacy).
/// </summary>
public sealed record GetPeriodosPendientesQuery(string PlantaCode, string? Metodo)
    : IRequest<IReadOnlyList<PeriodoPlanificableResponse>>;

public sealed record PeriodoPlanificableResponse(
    string PeriodCode,
    string Anio,
    string Mes,
    string Descripcion,
    DateTime FechaCierre);
