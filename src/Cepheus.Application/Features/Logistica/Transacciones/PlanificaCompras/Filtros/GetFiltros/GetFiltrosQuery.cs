using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.GetFiltros;

/// <summary>Filtros guardados de una planta (los activos primero).</summary>
public sealed record GetFiltrosQuery(string PlantaCode) : IRequest<IReadOnlyList<PlaniFiltroResponse>>;
