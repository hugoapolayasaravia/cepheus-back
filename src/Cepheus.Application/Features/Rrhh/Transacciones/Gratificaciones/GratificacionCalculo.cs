using System.Text.RegularExpressions;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Gratificaciones
{
    internal sealed record VariableGratificacion(string Code, string Kind, string? Definition);

    /// <summary>
    /// Reglas de la gratificación (legacy: PER_SP_ADD_GRATIFICACIONES): remuneración computable según la fórmula de
    /// tipo 003, y un sexto por cada mes laborado más los treintavos de los días sueltos.
    /// </summary>
    internal static class GratificacionCalculo
    {
        public const string TipoFormulaGratificacion = "003";

        private const int MesesMinimos = 3;

        /// <summary>Variables que solo se promedian si se cobraron en al menos tres meses (legacy: valida_vtf).</summary>
        private static readonly HashSet<string> ExigenTresMeses =
            new(StringComparer.OrdinalIgnoreCase) { "HEX", "B01", "B02", "B03", "B04", "B05", "B06" };

        /// <param name="meses">Por cada mes con planilla, los importes por concepto (p. ej. «A0015»).</param>
        public static Func<string, decimal> Valores(
            IReadOnlyDictionary<string, VariableGratificacion> variables,
            decimal sueldoBasico,
            bool asignacionFamiliar,
            IReadOnlyList<IReadOnlyDictionary<string, decimal>> meses)
        {
            var calculadas = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var enCurso = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            decimal Valor(string code)
            {
                // El básico y el indicador de asignación familiar salen de la persona, no de los acumulados.
                if (code.Equals("SBA", StringComparison.OrdinalIgnoreCase)) return sueldoBasico;
                if (code.Equals("AFA", StringComparison.OrdinalIgnoreCase)) return asignacionFamiliar ? 1m : 0m;
                if (calculadas.TryGetValue(code, out var ya)) return ya;

                if (!variables.TryGetValue(code, out var variable) || string.IsNullOrWhiteSpace(variable.Definition))
                    throw new InvalidOperationException($"La variable {code} no tiene definición para la gratificación.");
                if (!enCurso.Add(code))
                    throw new InvalidOperationException($"La variable {code} se define en función de sí misma.");

                decimal valor;
                if (variable.Kind == "A")
                {
                    var conceptos = Regex.Matches(variable.Definition, @"\d{4}").Select(m => "A" + m.Value).ToHashSet();
                    var porMes = meses
                        .Where(m => conceptos.Any(m.ContainsKey))
                        .Select(m => conceptos.Sum(c => m.TryGetValue(c, out var v) ? v : 0m))
                        .ToList();
                    valor = ExigenTresMeses.Contains(code) && porMes.Count < MesesMinimos ? 0m : porMes.Sum();
                }
                else
                {
                    ExpresionPlanilla expresion;
                    try { expresion = ExpresionPlanilla.Compilar(variable.Definition); }
                    catch (FormatException ex)
                    {
                        throw new InvalidOperationException($"La variable {code} no es válida: {ex.Message}");
                    }
                    valor = Math.Round(expresion.Evaluar(Valor), 4, MidpointRounding.AwayFromZero);
                }

                enCurso.Remove(code);
                calculadas[code] = valor;
                return valor;
            }

            return Valor;
        }

        /// <summary>Meses completos y días sueltos laborados en el periodo; null si ingresó después.</summary>
        public static (int Meses, int Dias)? TiempoLaborado(DateTime? ingreso, DateTime desde, DateTime hasta)
        {
            var completo = MesesEntre(desde, hasta) + 1;
            if (ingreso is not { } fecha || fecha.Date <= desde) return (completo, 0);
            if (fecha.Date > hasta) return null;

            if (fecha.Day == 1) return (MesesEntre(fecha, hasta) + 1, 0);
            var dias = DateTime.DaysInMonth(fecha.Year, fecha.Month) - fecha.Day + 1;
            return (MesesEntre(fecha, hasta), dias);
        }

        public static decimal Importe(decimal baseComputable, int meses, int dias)
            => Math.Round(baseComputable / 6m * meses + baseComputable / 6m / 30m * dias, 2, MidpointRounding.AwayFromZero);

        private static int MesesEntre(DateTime desde, DateTime hasta)
            => (hasta.Year - desde.Year) * 12 + hasta.Month - desde.Month;
    }
}
