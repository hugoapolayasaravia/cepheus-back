using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.ExportReporteDocumentosProveedores;

/// <summary>Excel de la consulta de documentos de proveedores con los mismos filtros de la pantalla.</summary>
public sealed record ExportReporteDocumentosProveedoresQuery(
    string? ProveedorCode,
    string? Origen,
    DateTime FechaDesde,
    DateTime FechaHasta) : IRequest<ExportFileResponse>;
