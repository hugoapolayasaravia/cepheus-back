using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ConsumosAnexos.ExportReporteConsumosAnexos;

/// <summary>Excel de Consumos x Anexos (mismos filtros de la pantalla). Vista: A = Anexos (totales por planta, centro, subcentro y anexo), D = Artículos (una fila por línea de vale).</summary>
public sealed record ExportReporteConsumosAnexosQuery(
    string PlantaCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? AccountingAccountCode,
    string? AccountingAttachmentTypeCode,
    string? AccountingAttachmentCode,
    string? CentroCostoCode,
    string? SubCentroCostoCode,
    string? PlantaAfectadaCode,
    string? Vista) : IRequest<ExportFileResponse>;
