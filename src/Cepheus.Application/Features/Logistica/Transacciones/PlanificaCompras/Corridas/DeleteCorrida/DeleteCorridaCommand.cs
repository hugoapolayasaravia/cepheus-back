using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.DeleteCorrida;

/// <summary>Elimina una corrida con sus cálculos y sugerencias (los hijos se borran en cascada).</summary>
public sealed record DeleteCorridaCommand(string PlantaCode, string PeriodCode, string NumeroProceso)
    : IRequest<PlaniMensajeResponse>;
