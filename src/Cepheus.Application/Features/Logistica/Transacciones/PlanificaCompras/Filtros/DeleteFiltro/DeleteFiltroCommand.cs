using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.DeleteFiltro;

/// <summary>Elimina un filtro. Las corridas que lo usaron conservan su nombre (FiltroNombre).</summary>
public sealed record DeleteFiltroCommand(int Id) : IRequest<PlaniMensajeResponse>;
