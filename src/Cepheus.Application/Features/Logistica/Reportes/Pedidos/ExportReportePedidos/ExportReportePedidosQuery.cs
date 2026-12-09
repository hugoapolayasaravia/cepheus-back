using Cepheus.Application.Comun.Models;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Pedidos.ExportReportePedidos;

/// <summary>Excel del reporte de Pedidos con los mismos filtros de la pantalla. Vista: R = Resumen (un renglón por pedido), D = Detalle (un renglón por artículo).</summary>
public sealed record ExportReportePedidosQuery(
    string? PlantaCode,
    string? SubCentroCostoCode,
    int? EstadoCode,
    DateTime FechaDesde,
    DateTime FechaHasta,
    string? Usuario,
    string? TipoPedidoCode,
    string? TipoValeCode,
    string? Vista) : IRequest<ExportFileResponse>;
