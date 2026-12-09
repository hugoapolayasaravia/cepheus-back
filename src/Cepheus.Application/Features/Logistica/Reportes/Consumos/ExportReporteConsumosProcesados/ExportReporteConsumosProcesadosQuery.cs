using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Consumos.ExportReporteConsumosProcesados;

/// <summary>
/// Excel del reporte de Consumos con los mismos filtros y el mismo formato de la pantalla.
/// </summary>
/// <param name="Vista">1 = Centro de Costo, 2 = Sub Centro de Costo, 3 = Familias y SubFamilias, 4 = Artículos (por defecto 1).</param>
public sealed record ExportReporteConsumosProcesadosQuery(
    string? PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? TipoFecha,
    string? CentroCostoCode,
    string? SubCentroCostoCode,
    string? TipoValeCode,
    string? Fuente,
    string? PlantaAfectadaCode,
    string? FamiliaCode,
    string? SubFamiliaCode,
    string? Vista) : IRequest<ExportFileResponse>;
