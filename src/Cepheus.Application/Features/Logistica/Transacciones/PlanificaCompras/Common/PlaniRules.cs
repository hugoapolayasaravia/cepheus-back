using System.Globalization;
using Cepheus.Application.Features.Logistica.Maestros.ControlCierres.Common;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;

/// <summary>Reglas y utilidades comunes de la Planificación de Compras.</summary>
public static class PlaniRules
{
    /// <summary>Valor que significa "sin restricción" en los filtros de lista.</summary>
    public const string Todos = "TODOS";

    public static string NormalizePlanta(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();

    public static bool IsValidPeriod(string? period) => ControlCierreRules.IsValidPeriod(period);

    public static string PeriodOf(DateTime date) => ControlCierreRules.PeriodOf(date);

    public static DateTime FirstDayOf(string period) =>
        new(int.Parse(period[..4], CultureInfo.InvariantCulture), int.Parse(period[4..], CultureInfo.InvariantCulture), 1);

    /// <summary>
    /// Fecha de cierre por defecto de un período a planificar: el último día del mes anterior
    /// (la pantalla del legacy planificaba el mes siguiente al último cierre).
    /// </summary>
    public static DateTime FechaCierreDe(string period) => FirstDayOf(period).AddDays(-1);

    public static string FormatCorrelativo(int numero) => numero.ToString("0000", CultureInfo.InvariantCulture);

    public static string NombreMes(string period)
    {
        var meses = new[] { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
        var primero = FirstDayOf(period);
        return $"{meses[primero.Month - 1]} {primero.Year}";
    }

    /// <summary>
    /// Convierte una lista "A,B,C" en un conjunto. null, vacío o "TODOS" significan sin restricción y devuelven null.
    /// </summary>
    public static HashSet<string>? ParseCsv(string? csv)
    {
        if (string.IsNullOrWhiteSpace(csv))
            return null;

        var items = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => x.ToUpperInvariant())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (items.Count == 0 || items.Contains(Todos))
            return null;

        return items;
    }

    /// <summary>Normaliza una lista de filtro: null / vacío / "TODOS" => null; si no, la misma lista sin espacios.</summary>
    public static string? NormalizeCsv(string? csv)
    {
        var set = ParseCsv(csv);
        return set is null ? null : string.Join(',', set.OrderBy(x => x, StringComparer.Ordinal));
    }
}
