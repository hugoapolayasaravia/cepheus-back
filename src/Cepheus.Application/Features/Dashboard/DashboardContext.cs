using System.Globalization;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Dashboard;

/// <summary>
/// Datos comunes de un tablero: mes elegido, almacenes a los que el usuario tiene acceso (se valida en el servidor, no solo
/// en la pantalla), moneda de visualización y tipo de cambio. Convierte montos en soles a dólares con el tipo de cambio
/// (venta) vigente a la fecha del documento.
/// </summary>
public sealed class DashboardContext
{
    public IUnitOfWork Uow { get; }
    public DateTime Mes { get; }
    public string Moneda { get; }
    public IReadOnlyList<string> Plantas { get; }
    public DateTime Hoy { get; } = DateTime.Today;
    public List<string> Notas { get; } = new();

    private readonly DateTime[] _tcFechas;
    private readonly decimal[] _tcValores;

    public bool EsUsd => Moneda == "USD";
    public DateTime Inicio13 => Mes.AddMonths(-12);
    public DateTime FinExcl => Mes.AddMonths(1);
    public string Periodo => Mes.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    private DashboardContext(IUnitOfWork uow, DateTime mes, string moneda, IReadOnlyList<string> plantas,
        DateTime[] tcFechas, decimal[] tcValores)
    {
        Uow = uow; Mes = mes; Moneda = moneda; Plantas = plantas; _tcFechas = tcFechas; _tcValores = tcValores;
    }

    public static async Task<DashboardContext> CrearAsync(
        IUnitOfWork uow, ICurrentUserService user, string? periodo, string? plantaCode, string? moneda, CancellationToken ct)
    {
        var hoy = DateTime.Today;
        var mes = new DateTime(hoy.Year, hoy.Month, 1);
        if (!string.IsNullOrWhiteSpace(periodo))
        {
            if (!DateTime.TryParseExact(periodo.Trim() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out mes))
                throw new InvalidOperationException("El periodo debe tener el formato yyyy-MM (por ejemplo 2026-12).");
        }

        var mon = string.IsNullOrWhiteSpace(moneda) ? "PEN" : moneda.Trim().ToUpperInvariant();
        if (mon != "PEN" && mon != "USD") throw new InvalidOperationException("La moneda debe ser PEN o USD.");

        // Solo los almacenes en los que el usuario está inscrito (mismo criterio que el resto de pantallas con almacén).
        var uid = user.UserId ?? throw new InvalidOperationException("No se pudo identificar al usuario.");
        var permitidas = await uow.Logistica.Catalogos.UsuariosPlanta.Query().AsNoTracking()
            .Where(x => x.UserId == uid).Select(x => x.PlantaCode).Distinct().ToListAsync(ct);
        if (permitidas.Count == 0)
            throw new InvalidOperationException("No tiene almacenes asignados. Pida que lo inscriban en «Usuarios por planta».");

        var filtro = string.IsNullOrWhiteSpace(plantaCode) || plantaCode.Trim().Equals("T", StringComparison.OrdinalIgnoreCase)
            ? null : plantaCode.Trim().ToUpperInvariant();
        IReadOnlyList<string> plantas;
        if (filtro is null) plantas = permitidas;
        else if (permitidas.Contains(filtro)) plantas = new[] { filtro };
        else throw new InvalidOperationException($"No tiene acceso al almacén {filtro}.");

        var desde = DateOnly.FromDateTime(mes.AddMonths(-14));
        var hasta = DateOnly.FromDateTime(mes.AddMonths(1));
        var tcs = await uow.Comunes.TiposCambio.Query().AsNoTracking()
            .Where(t => t.MonedaCode == "USD" && t.Date >= desde && t.Date <= hasta)
            .OrderBy(t => t.Date).Select(t => new { t.Date, t.SellRate }).ToListAsync(ct);

        var ctx = new DashboardContext(uow, mes, mon, plantas,
            tcs.Select(t => t.Date.ToDateTime(TimeOnly.MinValue)).ToArray(), tcs.Select(t => t.SellRate).ToArray());
        if (ctx.EsUsd && tcs.Count == 0)
            ctx.Notas.Add("No hay tipo de cambio registrado en el periodo: los importes en dólares no pueden convertirse.");
        return ctx;
    }

    /// <summary>Tipo de cambio venta vigente a la fecha (el último anterior o igual; si no hay, el primero disponible).</summary>
    public decimal Tc(DateTime fecha)
    {
        if (_tcFechas.Length == 0) return 1m;
        var i = Array.BinarySearch(_tcFechas, fecha.Date);
        if (i < 0) i = ~i - 1;
        if (i < 0) i = 0;
        var tc = _tcValores[i];
        return tc > 0 ? tc : 1m;
    }

    /// <summary>Importe en soles → moneda de visualización.</summary>
    public decimal Conv(decimal soles, DateTime fecha) => EsUsd ? soles / Tc(fecha) : soles;

    /// <summary>Importe de un documento (en su moneda, con su propio tipo de cambio) → soles.</summary>
    public static decimal ASoles(decimal monto, string monedaCode, decimal tcDocumento)
        => monedaCode == "USD" ? monto * (tcDocumento > 0 ? tcDocumento : 1m) : monto;

    public static int Idx(DateTime d) => d.Year * 12 + d.Month;

    public IReadOnlyList<DateTime> Meses12 => Enumerable.Range(0, 12).Select(i => Mes.AddMonths(i - 11)).ToList();

    private static readonly string[] MesesCortos = { "ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic" };
    public static string Etiqueta(DateTime m) => $"{MesesCortos[m.Month - 1]} {m.Year % 100:00}";

    public static Dictionary<int, decimal> PorMes<T>(IEnumerable<T> filas, Func<T, DateTime> fecha, Func<T, decimal> valor)
        => filas.GroupBy(f => Idx(fecha(f))).ToDictionary(g => g.Key, g => g.Sum(valor));

    public IReadOnlyList<decimal> Serie12(Dictionary<int, decimal> porMes)
        => Meses12.Select(m => Math.Round(porMes.GetValueOrDefault(Idx(m)), 2)).ToList();

    public decimal En(Dictionary<int, decimal> porMes, int mesesAtras)
        => Math.Round(porMes.GetValueOrDefault(Idx(Mes.AddMonths(-mesesAtras))), 2);

    public DashKpi Kpi(string clave, string titulo, Dictionary<int, decimal> porMes, string formato, bool menorEsMejor = false, string? nota = null)
        => new(clave, titulo, En(porMes, 0), En(porMes, 1), En(porMes, 12), formato, menorEsMejor, nota);

    public static decimal Redondear(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
}
