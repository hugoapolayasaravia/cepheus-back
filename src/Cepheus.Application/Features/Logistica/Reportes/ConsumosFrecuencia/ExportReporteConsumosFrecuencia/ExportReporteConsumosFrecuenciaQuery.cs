using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ConsumosFrecuencia.ExportReporteConsumosFrecuencia;

/// <summary>Excel de Consumos por Frecuencia (mismos filtros de la pantalla): un artículo por fila y un mes por columna.</summary>
public sealed record ExportReporteConsumosFrecuenciaQuery(
    string PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? FamiliaCode,
    string? SubFamiliaCode) : IRequest<ExportFileResponse>;
