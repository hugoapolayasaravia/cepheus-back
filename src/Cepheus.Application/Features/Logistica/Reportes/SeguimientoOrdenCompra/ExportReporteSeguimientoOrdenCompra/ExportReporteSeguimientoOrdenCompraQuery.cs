using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.SeguimientoOrdenCompra.ExportReporteSeguimientoOrdenCompra;

/// <summary>
/// Excel del Seguimiento de Orden de Compra (mismos filtros de la pantalla).
/// Vista: P = por Proveedor, A = por Artículo. Tipo (solo para A): R = Resumen (sin abrir cada Nota de Ingreso), D = Detalle.
/// </summary>
public sealed record ExportReporteSeguimientoOrdenCompraQuery(
    string PlantaCode,
    string? OrdenCompraCode,
    DateTime? FechaDesde,
    DateTime? FechaHasta,
    string? ProveedorCode,
    string? ArticuloCode,
    string? FamiliaCode,
    string? SubFamiliaCode,
    string? Vista,
    string? Tipo) : IRequest<ExportFileResponse>;
