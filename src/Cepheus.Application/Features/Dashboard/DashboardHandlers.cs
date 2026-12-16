using System.Globalization;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using MediatR;

namespace Cepheus.Application.Features.Dashboard;

public sealed class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, DashboardResponse>
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _user;
    public GetDashboardQueryHandler(IUnitOfWork uow, ICurrentUserService user) { _uow = uow; _user = user; }

    public async Task<DashboardResponse> Handle(GetDashboardQuery r, CancellationToken ct)
    {
        var tablero = (r.Tablero ?? "").Trim().ToLowerInvariant();
        if (tablero is not ("portada" or "abastecimiento" or "mantenimiento" or "inventario" or "consumo"))
            throw new KeyNotFoundException($"El tablero «{r.Tablero}» no existe.");

        var ctx = await DashboardContext.CrearAsync(_uow, _user, r.Periodo, r.PlantaCode, r.Moneda, ct);
        return tablero switch
        {
            "portada" => await PortadaBuilder.ConstruirAsync(ctx, ct),
            "abastecimiento" => await AbastecimientoBuilder.ConstruirAsync(ctx, ct),
            "inventario" => await InventarioBuilder.ConstruirAsync(ctx, ct),
            "consumo" => await ConsumoBuilder.ConstruirAsync(ctx, ct),
            _ => await MantenimientoBuilder.ConstruirAsync(ctx, ct),
        };
    }
}

/// <summary>Excel del tablero: indicadores, series de los gráficos y tablas, uno debajo del otro (mismos datos de la pantalla).</summary>
public sealed class ExportDashboardQueryHandler : IRequestHandler<ExportDashboardQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportDashboardQueryHandler(ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender; _exportService = exportService; _reportSettings = reportSettings; _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportDashboardQuery r, CancellationToken ct)
    {
        var d = await _sender.Send(new GetDashboardQuery(r.Tablero, r.Periodo, r.PlantaCode, r.Moneda), ct);

        var filas = new List<object?[]>();
        object?[] Fila(params object?[] v) => v;
        void Blanco() => filas.Add(Fila("", "", "", "", "", ""));

        filas.Add(Fila("INDICADORES", "", "", "", "", ""));
        filas.Add(Fila("Indicador", "Periodo elegido", "Mes anterior", "Mismo mes año anterior", "Unidad", ""));
        foreach (var k in d.Kpis)
            filas.Add(Fila(k.Titulo, k.Valor, k.Anterior, k.AnioAnterior, Unidad(k.Formato, d.Moneda), ""));
        Blanco();

        foreach (var g in d.Graficos)
        {
            filas.Add(Fila(g.Titulo.ToUpperInvariant(), "", "", "", "", ""));
            filas.Add(Fila(new object?[] { "" }.Concat(g.Series.Select(s => (object?)s.Nombre)).Concat(Enumerable.Repeat<object?>("", Math.Max(0, 5 - g.Series.Count))).ToArray()));
            for (var i = 0; i < g.Etiquetas.Count; i++)
                filas.Add(Fila(new object?[] { g.Etiquetas[i] }.Concat(g.Series.Select(s => (object?)s.Valores[i])).Concat(Enumerable.Repeat<object?>("", Math.Max(0, 5 - g.Series.Count))).ToArray()));
            Blanco();
        }

        foreach (var t in d.Tablas)
        {
            filas.Add(Fila(t.Titulo.ToUpperInvariant(), "", "", "", "", ""));
            filas.Add(Pad(t.Columnas.Cast<object?>().ToArray()));
            foreach (var f in t.Filas)
                filas.Add(Pad(f.Select(v => v is DateTime dt ? dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : v).ToArray()));
            Blanco();
        }
        foreach (var n in d.Notas) filas.Add(Fila("Nota: " + n, "", "", "", "", ""));

        var ancho = filas.Max(f => f.Length);
        var cabecera = Enumerable.Range(0, ancho).Select(i => i == 0 ? $"Dashboard {d.Titulo}" : "").ToList();
        var filtros = new List<string>
        {
            $"Periodo {d.Periodo}", $"Moneda {d.Moneda}",
            $"Almacenes {(d.Plantas.Count > 6 ? d.Plantas.Count + " almacenes" : string.Join(", ", d.Plantas))}"
        };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser,
            $"Dashboard {d.Titulo}", $"dashboard_{d.Tablero}_{d.Periodo}", cabecera,
            filas.Select(f => f.Length == ancho ? f : f.Concat(Enumerable.Repeat<object?>("", ancho - f.Length)).ToArray()).ToList(),
            filtros);
    }

    private static object?[] Pad(object?[] v) => v.Length >= 6 ? v : v.Concat(Enumerable.Repeat<object?>("", 6 - v.Length)).ToArray();

    private static string Unidad(string formato, string moneda) => formato switch
    {
        "money" => moneda == "USD" ? "US$" : "S/",
        "pct" => "%",
        "days" => "días",
        "hours" => "horas",
        _ => "unidades"
    };
}
