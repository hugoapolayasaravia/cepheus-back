using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.GetReporteEstadoCuentaProveedores;

/// <summary>
/// Estado de cuenta de proveedores a una fecha de corte (legacy: ad_rpt_com_docxpagar / dw_rpt_documentos_por_pagar).
/// Documentos con recepción hasta la fecha de corte y saldo pendiente mayor a cero, distribuidos por antigüedad desde la
/// recepción: 0-7, 8-15, 16-30, 31-45 y más de 45 días. Importes en soles.
/// </summary>
/// <param name="PlantaCode">null, T o ZZ = todas las plantas. La planta de un documento es la de su primera línea de detalle (OF si no tiene).</param>
public sealed record GetReporteEstadoCuentaProveedoresQuery(
    string? PlantaCode,
    string? ProveedorCode,
    DateTime FechaCorte) : IRequest<ReporteEstadoCuentaProveedoresResponse>;
