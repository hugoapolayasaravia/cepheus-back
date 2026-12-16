using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.ExportReporteCancelacionesProveedores;

/// <summary>Excel del listado de cancelaciones con los mismos filtros de la pantalla.</summary>
public sealed record ExportReporteCancelacionesProveedoresQuery(
    string? Ruc,
    string? BancoCode,
    string? NumeroCheque,
    string? NumeroComprobanteRetencion,
    string? Operacion,
    DateTime? FechaDesde,
    DateTime? FechaHasta) : IRequest<ExportFileResponse>;
