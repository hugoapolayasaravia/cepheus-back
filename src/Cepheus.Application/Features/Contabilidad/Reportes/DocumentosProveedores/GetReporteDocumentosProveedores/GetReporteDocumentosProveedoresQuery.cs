using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Reportes.DocumentosProveedores.GetReporteDocumentosProveedores;

/// <summary>
/// Consulta de documentos de proveedores (legacy: w_com_con_documentos_transportes / com_sp_Lis_Documentos): documentos de
/// compra registrados entre dos fechas de proceso, de un proveedor y/o de un origen.
/// </summary>
/// <param name="Origen">C = Contabilidad, L = Logística, J = Caja chica, T = Transportes; null, Z o vacío = todos.</param>
public sealed record GetReporteDocumentosProveedoresQuery(
    string? ProveedorCode,
    string? Origen,
    DateTime FechaDesde,
    DateTime FechaHasta) : IRequest<ReporteDocumentosProveedoresResponse>;
