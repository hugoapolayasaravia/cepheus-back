using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Comun.Utilidades;

namespace Cepheus.Application.Features.Logistica.Reportes.Common;

/// <summary>
/// Arma el Excel (.xlsx) de un reporte de Logística a partir de encabezados y filas ya calculadas. Lo usan los
/// handlers de exportación de los reportes (mismo archivo estándar que los catálogos: ClosedXML, encabezado en negrita,
/// filtros y primera fila fija). Los importes (decimal) salen como número.
/// </summary>
public static class ReporteExcel
{
    private sealed record Fila(object?[] V);

    public static ExportFileResponse Construir(
        IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser,
        string titulo, string archivoBase,
        IReadOnlyList<string> cabecera, IReadOnlyList<object?[]> filas, IReadOnlyList<string> filtros)
    {
        var items = filas.Select(v => new Fila(v)).ToList();
        var catalogo = cabecera
            .Select((h, i) => new ExportColumn<Fila>($"c{i}", h, f => f.V[i]))
            .ToList();

        return ExportBuilder.Build(
            exportService, reportSettings, currentUser, ExportFormat.Excel,
            titulo, archivoBase, items, catalogo,
            null, catalogo.Select(c => c.Key).ToArray(), filtros);
    }
}
