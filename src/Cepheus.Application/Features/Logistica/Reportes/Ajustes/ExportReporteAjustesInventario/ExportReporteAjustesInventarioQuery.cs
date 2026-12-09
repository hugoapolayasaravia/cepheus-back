using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Ajustes.ExportReporteAjustesInventario;

/// <summary>Excel del reporte de Ajustes de Inventario (mismos filtros de la pantalla). Vista: R = Resumen (un renglón por ajuste y tipo), D = Detalle (un renglón por artículo).</summary>
public sealed record ExportReporteAjustesInventarioQuery(
    string PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? Tipo,
    string? Vista) : IRequest<ExportFileResponse>;
