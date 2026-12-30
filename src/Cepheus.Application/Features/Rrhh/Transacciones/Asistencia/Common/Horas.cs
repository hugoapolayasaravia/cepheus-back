using System.Globalization;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common
{
    /// <summary>Conversión de horas del día entre texto ("HH:mm" o "HH:mm:ss") y TimeSpan.</summary>
    internal static class Horas
    {
        private static readonly string[] Formats = { @"h\:mm", @"hh\:mm", @"h\:mm\:ss", @"hh\:mm\:ss" };

        public static bool EsValida(string? text)
            => string.IsNullOrWhiteSpace(text) || Parse(text) is not null;

        public static TimeSpan? Parse(string? text)
            => !string.IsNullOrWhiteSpace(text)
               && TimeSpan.TryParseExact(text.Trim(), Formats, CultureInfo.InvariantCulture, out var value)
               && value < TimeSpan.FromDays(1)
                ? value
                : null;

        public static string? Texto(TimeSpan? value)
            => value is { } v ? v.ToString(v.Seconds == 0 ? @"hh\:mm" : @"hh\:mm\:ss", CultureInfo.InvariantCulture) : null;

        public static int? Minutos(TimeSpan? value) => value is { } v ? (int)v.TotalMinutes : null;
    }
}
