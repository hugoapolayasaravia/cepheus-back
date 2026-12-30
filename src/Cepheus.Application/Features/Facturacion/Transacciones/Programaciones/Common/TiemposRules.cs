using System.Globalization;
using Cepheus.Domain.Facturacion.Enum;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Programaciones.Common;

/// <summary>Reglas comunes de tiempos de despacho (guías y bombas). Legacy: w_ges_bus_programacion_ot_guia.</summary>
public static class TiemposRules
{
    /// <summary>
    /// "HH:mm" -> hora. Vacío, "  :  " o "00:00" = sin dato (null), igual que el legacy.
    /// Hora fuera de 00-23 o minuto fuera de 00-59 es error.
    /// </summary>
    public static TimeOnly? ParseHora(string? value, string label)
    {
        var v = (value ?? string.Empty).Trim();

        if (v.Length == 0 || v.Replace(":", string.Empty).Trim().Length == 0)
        {
            return null;
        }

        if (!TimeOnly.TryParseExact(v, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
        {
            throw new InvalidOperationException($"{label}: hora no válida ({v}). Use HH:mm con hora 00-23 y minuto 00-59.");
        }

        return t == TimeOnly.MinValue ? null : t;
    }

    public static string? Format(TimeOnly? t) => t?.ToString("HH:mm", CultureInfo.InvariantCulture);

    public static TurnoDespacho ParseTurno(string? value)
    {
        var v = (value ?? string.Empty).Trim().ToUpperInvariant();

        if (v.Length != 1 || (v[0] != 'M' && v[0] != 'T' && v[0] != 'N'))
        {
            throw new InvalidOperationException("Seleccione un turno (M, T o N).");
        }

        return (TurnoDespacho)v[0];
    }

    public static string TurnoCode(TurnoDespacho t) => ((char)t).ToString();

    /// <summary>
    /// Avisos no bloqueantes del PB ("Se grabará bajo su responsabilidad"): la secuencia esperada es
    /// salida de planta &lt; llegada a obra &lt; inicio vaceado &lt; fin vaceado &lt; salida de obra &lt; llegada a planta.
    /// Solo se avisa cuando el tiempo posterior está registrado. No contempla cruce de medianoche (igual que el legacy).
    /// </summary>
    public static List<string> Warnings(
        TimeOnly? plantDeparture, TimeOnly? workArrival, TimeOnly? start, TimeOnly? end,
        TimeOnly? workDeparture, TimeOnly? plantArrival)
    {
        var w = new List<string>();

        static bool Bad(TimeOnly? before, TimeOnly? after) => after.HasValue && before.HasValue && before.Value > after.Value;

        if (Bad(workDeparture, plantArrival)) w.Add("Llegada a Planta es menor a Salida de Obra.");
        if (Bad(end, workDeparture)) w.Add("Salida de Obra es menor a Fin de vaceado.");
        if (Bad(start, end)) w.Add("Fin de vaceado es menor a Inicio de vaceado.");
        if (Bad(workArrival, start)) w.Add("Inicio de vaceado es menor a Llegada a obra.");
        if (Bad(plantDeparture, workArrival)) w.Add("Llegada a obra es menor a Salida de planta.");

        return w;
    }
}
