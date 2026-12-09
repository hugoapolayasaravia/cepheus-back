using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosFrecuencia.GetReporteConsumosFrecuencia;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ConsumosFrecuencia.ExportReporteConsumosFrecuencia;

/// <summary>
/// Excel de Consumos por Frecuencia: igual que la pantalla (un artículo por fila, una columna por mes con la cantidad,
/// la frecuencia = meses con consumo y el total).
/// </summary>
public sealed class ExportReporteConsumosFrecuenciaQueryHandler : IRequestHandler<ExportReporteConsumosFrecuenciaQuery, ExportFileResponse>
{
    private static readonly string[] Meses = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };

    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteConsumosFrecuenciaQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteConsumosFrecuenciaQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteConsumosFrecuenciaQuery(r.PlantaCode, r.FechaDesde, r.FechaHasta, r.FamiliaCode, r.SubFamiliaCode), ct);

        // Todos los meses del rango (aunque algún mes no tenga consumo).
        var meses = new List<(int Anio, int Mes)>();
        for (var d = new DateTime(datos.FechaDesde.Year, datos.FechaDesde.Month, 1); d <= datos.FechaHasta; d = d.AddMonths(1))
            meses.Add((d.Year, d.Month));

        var cab = new List<string> { "Código", "Descripción", "UM", "Precio promedio" };
        cab.AddRange(meses.Select(m => $"{Meses[m.Mes - 1]} {m.Anio}"));
        cab.Add("Frecuencia");
        cab.Add("Total");

        var filas = datos.Filas.GroupBy(x => new { x.ArticuloCode, x.ArticuloNombre, x.UnidadMedidaCode })
            .OrderBy(g => g.Key.ArticuloCode, StringComparer.Ordinal)
            .Select(g =>
            {
                var porMes = g.GroupBy(x => (x.Anio, x.Mes)).ToDictionary(x => x.Key, x => x.Sum(y => y.Cantidad));
                // Precio promedio: costo promedio vigente del artículo; si no tiene stock, el promedio de los precios consumidos.
                var precio = g.Select(x => x.PrecioPromedioStock).FirstOrDefault(p => p.HasValue) ?? g.Average(x => x.PrecioPromedioConsumo);
                var v = new List<object?> { g.Key.ArticuloCode, g.Key.ArticuloNombre, g.Key.UnidadMedidaCode, precio };
                foreach (var m in meses) v.Add(porMes.TryGetValue(m, out var c) ? c : 0m);
                v.Add(porMes.Values.Count(c => c > 0));
                v.Add(porMes.Values.Sum());
                return v.ToArray();
            }).ToList();

        var filtros = new List<string> { $"Almacén {datos.PlantaCode}", $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Consumos por Frecuencia", "consumos_frecuencia", cab, filas, filtros);
    }
}
