using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.CancelacionesProveedores.GetReporteCancelacionesProveedores;

/// <summary>
/// Listado de cancelaciones a proveedores (legacy: com_Listado_Cheques_Proveedores / dw_rpt_lst_cancelaciones_proveedores).
/// Una fila por documento cancelado: los documentos de compra de la cancelación y, en Clientes y Mixtos, también los
/// de venta. Si se indica la operación se ignoran los demás filtros (igual que el legacy); si no, las fechas son obligatorias.
/// </summary>
public sealed record GetReporteCancelacionesProveedoresQuery(
    string? Ruc,
    string? BancoCode,
    string? NumeroCheque,
    string? NumeroComprobanteRetencion,
    string? Operacion,
    DateTime? FechaDesde,
    DateTime? FechaHasta) : IRequest<ReporteCancelacionesProveedoresResponse>;
