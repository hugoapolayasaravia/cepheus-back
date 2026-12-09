using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.InventarioPermanente.ExportReporteInventarioPermanenteValorizado;

/// <summary>Excel del Inventario Permanente Valorizado (mismos filtros de la pantalla). Vista: R = Resumen (un renglón por artículo), D = Detalle (un renglón por movimiento).</summary>
public sealed record ExportReporteInventarioPermanenteValorizadoQuery(
    string PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? FamiliaCode,
    string? FamiliaHastaCode,
    string? SubFamiliaCode,
    string? SubFamilia2Code,
    string? Vista) : IRequest<ExportFileResponse>;
