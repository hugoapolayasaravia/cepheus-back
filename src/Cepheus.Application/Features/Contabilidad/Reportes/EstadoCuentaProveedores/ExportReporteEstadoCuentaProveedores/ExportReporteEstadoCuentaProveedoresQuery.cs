using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.ExportReporteEstadoCuentaProveedores;

/// <summary>Excel del estado de cuenta de proveedores con los mismos filtros de la pantalla.</summary>
public sealed record ExportReporteEstadoCuentaProveedoresQuery(
    string? PlantaCode,
    string? ProveedorCode,
    DateTime FechaCorte) : IRequest<ExportFileResponse>;
