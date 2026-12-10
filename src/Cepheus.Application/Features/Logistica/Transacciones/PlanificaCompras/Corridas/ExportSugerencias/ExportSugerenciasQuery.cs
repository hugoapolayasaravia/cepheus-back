using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.ExportSugerencias;

/// <summary>Excel de las sugerencias de una corrida (mismos filtros de la pantalla de Resultado).</summary>
public sealed record ExportSugerenciasQuery(
    string PlantaCode,
    string PeriodCode,
    string NumeroProceso,
    bool SoloPendientes = true,
    bool SoloConSugerencia = false) : IRequest<ExportFileResponse>;
