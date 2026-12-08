using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Compras.ExportReporteCompras;

/// <summary>
/// Excel del reporte de Compras con el mismo criterio de la pantalla: mismos filtros, mismo orden y la misma vista.
/// </summary>
/// <param name="Vista">R = Resumen (un renglón por documento), D = Detalle (además los artículos). Por defecto R.</param>
/// <param name="Orden">Códigos del legacy: 01 Nota de Ingreso, 02 O.C., 03 Fecha de emisión, 04 Tipo de documento,
/// 05 Documento, 06 RUC, 07 Proveedor, 08 Neto. Por defecto 01.</param>
public sealed record ExportReporteComprasQuery(
    string PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? Atencion,
    string? ProveedorCode,
    string? ComprobanteCode,
    string? Vista,
    string? Orden,
    bool Descendente) : IRequest<ExportFileResponse>;
