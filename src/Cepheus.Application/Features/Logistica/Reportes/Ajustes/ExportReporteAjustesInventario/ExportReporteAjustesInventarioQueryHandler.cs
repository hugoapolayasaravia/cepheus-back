using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Ajustes.GetReporteAjustesInventario;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Ajustes.ExportReporteAjustesInventario;

/// <summary>Excel de Ajustes de Inventario: reutiliza la consulta de la pantalla. Cada fila lleva el tipo (Sobrante/Faltante); al final va el total general.</summary>
public sealed class ExportReporteAjustesInventarioQueryHandler : IRequestHandler<ExportReporteAjustesInventarioQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteAjustesInventarioQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteAjustesInventarioQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteAjustesInventarioQuery(r.PlantaCode, r.FechaDesde, r.FechaHasta, r.Tipo), ct);
        var detalle = string.Equals(r.Vista?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
        var ordenadas = datos.Filas.OrderBy(x => x.Tipo == "Sobrante" ? 0 : 1).ThenBy(x => x.AjusteCode, StringComparer.Ordinal).ThenBy(x => x.ArticuloCode, StringComparer.Ordinal).ToList();

        string[] cab;
        List<object?[]> filas;
        if (detalle)
        {
            cab = new[] { "Tipo", "Almacén", "Ajuste", "F. entrega", "Usuario", "Artículo", "Descripción", "UM", "Cantidad", "Precio", "Total S/" };
            filas = ordenadas.Select(x => new object?[] { x.Tipo, x.PlantaCode, x.AjusteCode, x.FechaEntrega.ToString("dd/MM/yyyy"), x.Usuario, x.ArticuloCode, x.ArticuloNombre, x.UnidadMedidaCode, x.Cantidad, x.Precio, x.Total }).ToList();
        }
        else
        {
            cab = new[] { "Tipo", "Almacén", "Ajuste", "F. entrega", "Usuario", "Total S/" };
            filas = ordenadas.GroupBy(x => new { x.Tipo, x.PlantaCode, x.AjusteCode, x.FechaEntrega, x.Usuario })
                .Select(g => new object?[] { g.Key.Tipo, g.Key.PlantaCode, g.Key.AjusteCode, g.Key.FechaEntrega.ToString("dd/MM/yyyy"), g.Key.Usuario, g.Sum(x => x.Total) })
                .ToList();
        }

        var filaTotal = new object?[cab.Length];
        filaTotal[0] = "TOTAL GENERAL";
        filaTotal[^1] = datos.Filas.Sum(x => x.Total);
        filas.Add(filaTotal);

        var filtros = new List<string> { $"Almacén {datos.PlantaCode}", $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Ajustes de Inventario", detalle ? "ajustes_detalle" : "ajustes_resumen", cab, filas, filtros);
    }
}
