namespace Cepheus.Application.Features.Contabilidad.Reportes.Common;

/// <summary>
/// Reglas compartidas por los reportes de Contabilidad (traducidas de los SP legado com_* / ad_rpt_com_*).
/// Un filtro "T" (todos) del legacy equivale a no enviar el parámetro.
/// </summary>
public static class ReporteContabilidadRules
{
    public static bool EsTodos(string? valor)
        => string.IsNullOrWhiteSpace(valor) || valor.Trim().Equals("T", StringComparison.OrdinalIgnoreCase);

    /// <summary>Código normalizado (mayúsculas), o null si el filtro es "todos".</summary>
    public static string? Filtro(string? valor) => EsTodos(valor) ? null : valor!.Trim().ToUpperInvariant();

    /// <summary>Rango [desde, hasta) para incluir todo el día de la fecha final.</summary>
    public static (DateTime Desde, DateTime HastaExclusivo) Rango(DateTime desde, DateTime hasta)
        => (desde.Date, hasta.Date.AddDays(1));

    /// <summary>Operación de cancelación: el legacy la completa con ceros a 10 posiciones (fg_cero).</summary>
    public static string? Operacion(string? valor)
    {
        if (EsTodos(valor)) return null;
        var v = valor!.Trim();
        return v.All(char.IsDigit) && v.Length < 10 ? v.PadLeft(10, '0') : v;
    }
}
