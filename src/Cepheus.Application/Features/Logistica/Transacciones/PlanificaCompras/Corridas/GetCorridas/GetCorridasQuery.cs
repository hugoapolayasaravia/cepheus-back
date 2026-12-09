using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetCorridas;

/// <summary>Corridas de una planta, las más recientes primero.</summary>
public sealed record GetCorridasQuery(string PlantaCode) : IRequest<IReadOnlyList<PlaniCorridaResponse>>;
