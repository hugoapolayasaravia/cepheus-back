using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ComprasAdm.ExportReporteComprasAdm;

/// <summary>Excel de Compras Adm (mismos filtros de la pantalla). Vista: R = Resumen (un renglón por orden), D = Detalle (un renglón por ítem).</summary>
public sealed record ExportReporteComprasAdmQuery(
    string? PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? ProveedorCode,
    string? ComprobanteCode,
    string? CompradorCode,
    int? EstadoCode,
    string? Vista) : IRequest<ExportFileResponse>;
