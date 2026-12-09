using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ConsumosCentroCostoArticulos.ExportReporteConsumosCentroCostoArticulos;

/// <summary>
/// Excel de "Listado de Vales" y "Consumo por Artículo" (misma consulta, distinto formato). Mismos filtros que la pantalla.
/// </summary>
/// <param name="Formato">V = Listado de Vales, A = Consumo por Artículo (por defecto V).</param>
/// <param name="Vista">1 = Artículos, 2 = Familias y Sub Familias (por defecto 1).</param>
public sealed record ExportReporteConsumosCentroCostoArticulosQuery(
    string? PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? TipoFecha,
    string? CentroCostoCode,
    string? SubCentroCostoCode,
    string? ArticuloCode,
    string? FamiliaCode,
    string? SubFamiliaCode,
    string? TrabajadorCode,
    string? TipoValeCode,
    int? EstadoDetalleCode,
    int? EstadoCode,
    string? PlantaAfectadaCode,
    string? TipoOrdenCode,
    string? Fuente,
    string? Formato,
    string? Vista) : IRequest<ExportFileResponse>;
