using System.Globalization;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo
{
    /// <summary>
    /// Fórmula de planilla compilada. Admite números, variables, + - * /, paréntesis, comparaciones,
    /// AND / OR y CASE WHEN ... THEN ... ELSE ... END (la sintaxis que usan las fórmulas del legacy).
    /// No ejecuta SQL ni código: solo estas operaciones sobre decimal.
    /// </summary>
    public sealed class ExpresionPlanilla
    {
        private readonly Func<Func<string, decimal>, decimal> _eval;

        public IReadOnlyCollection<string> Variables { get; }

        private ExpresionPlanilla(Func<Func<string, decimal>, decimal> eval, HashSet<string> variables)
        {
            _eval = eval;
            Variables = variables;
        }

        /// <param name="valor">Devuelve el valor de una variable (nombre en mayúsculas).</param>
        public decimal Evaluar(Func<string, decimal> valor) => _eval(valor);

        /// <exception cref="FormatException">La fórmula no se puede interpretar.</exception>
        public static ExpresionPlanilla Compilar(string texto)
        {
            var parser = new Parser(Tokenizar(texto));
            var eval = parser.Expresion();
            parser.Fin();
            return new ExpresionPlanilla(eval, parser.Variables);
        }

        private static List<string> Tokenizar(string s)
        {
            var tokens = new List<string>();
            var i = 0;
            while (i < s.Length)
            {
                var c = s[i];
                if (char.IsWhiteSpace(c) || c == '\0') { i++; continue; }
                var start = i;
                if (char.IsDigit(c) || c == '.')
                {
                    while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++;
                }
                else if (char.IsLetter(c))
                {
                    while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_')) i++;
                }
                else if (i + 1 < s.Length && s.Substring(i, 2) is "<=" or ">=" or "<>")
                {
                    i += 2;
                }
                else if ("+-*/()<>=".Contains(c))
                {
                    i++;
                }
                else
                {
                    throw new FormatException($"Carácter no permitido en la fórmula: '{c}'.");
                }
                tokens.Add(s[start..i].ToUpperInvariant());
            }
            return tokens;
        }

        private sealed class Parser
        {
            private readonly List<string> _tokens;
            private int _pos;

            public Parser(List<string> tokens) => _tokens = tokens;

            public HashSet<string> Variables { get; } = new(StringComparer.Ordinal);

            private string? Actual => _pos < _tokens.Count ? _tokens[_pos] : null;

            private bool Aceptar(string token)
            {
                if (Actual != token) return false;
                _pos++;
                return true;
            }

            private void Exigir(string token)
            {
                if (!Aceptar(token)) throw new FormatException($"Se esperaba '{token}' en la fórmula.");
            }

            public void Fin()
            {
                if (Actual is not null) throw new FormatException($"Texto inesperado en la fórmula: '{Actual}'.");
            }

            public Func<Func<string, decimal>, decimal> Expresion()
            {
                var left = Termino();
                while (Actual is "+" or "-")
                {
                    var op = _tokens[_pos++];
                    var a = left;
                    var b = Termino();
                    left = op == "+" ? v => a(v) + b(v) : v => a(v) - b(v);
                }
                return left;
            }

            private Func<Func<string, decimal>, decimal> Termino()
            {
                var left = Factor();
                while (Actual is "*" or "/")
                {
                    var op = _tokens[_pos++];
                    var a = left;
                    var b = Factor();
                    // Dividir entre cero da cero: una fórmula no debe tumbar la planilla de todos.
                    left = op == "*" ? v => a(v) * b(v) : v => { var d = b(v); return d == 0 ? 0 : a(v) / d; };
                }
                return left;
            }

            private Func<Func<string, decimal>, decimal> Factor()
            {
                if (Aceptar("-"))
                {
                    var f = Factor();
                    return v => -f(v);
                }
                if (Aceptar("+")) return Factor();
                if (Aceptar("("))
                {
                    var e = Expresion();
                    Exigir(")");
                    return e;
                }
                if (Aceptar("CASE")) return Caso();

                var t = Actual ?? throw new FormatException("La fórmula está incompleta.");
                _pos++;
                if (char.IsDigit(t[0]) || t[0] == '.')
                {
                    if (!decimal.TryParse(t, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var n))
                        throw new FormatException($"Número no válido: '{t}'.");
                    return _ => n;
                }
                if (!char.IsLetter(t[0]) || t is "WHEN" or "THEN" or "ELSE" or "END" or "AND" or "OR")
                    throw new FormatException($"Texto inesperado en la fórmula: '{t}'.");

                Variables.Add(t);
                return v => v(t);
            }

            private Func<Func<string, decimal>, decimal> Caso()
            {
                var ramas = new List<(Func<Func<string, decimal>, bool> Si, Func<Func<string, decimal>, decimal> Valor)>();
                while (Aceptar("WHEN"))
                {
                    var si = Condicion();
                    Exigir("THEN");
                    ramas.Add((si, Expresion()));
                }
                if (ramas.Count == 0) throw new FormatException("CASE sin WHEN.");
                Func<Func<string, decimal>, decimal> otro = _ => 0m;
                if (Aceptar("ELSE")) otro = Expresion();
                Exigir("END");

                return v =>
                {
                    foreach (var (si, valor) in ramas)
                        if (si(v)) return valor(v);
                    return otro(v);
                };
            }

            private Func<Func<string, decimal>, bool> Condicion()
            {
                var left = Conjuncion();
                while (Aceptar("OR"))
                {
                    var a = left;
                    var b = Conjuncion();
                    left = v => a(v) || b(v);
                }
                return left;
            }

            private Func<Func<string, decimal>, bool> Conjuncion()
            {
                var left = Comparacion();
                while (Aceptar("AND"))
                {
                    var a = left;
                    var b = Comparacion();
                    left = v => a(v) && b(v);
                }
                return left;
            }

            private Func<Func<string, decimal>, bool> Comparacion()
            {
                // Un paréntesis puede abrir una condición "(a > 0 OR b > 0)" o una operación "(a + b) > 0".
                var marca = _pos;
                if (Aceptar("("))
                {
                    try
                    {
                        var dentro = Condicion();
                        Exigir(")");
                        if (Actual is null or "AND" or "OR" or "THEN" or ")") return dentro;
                    }
                    catch (FormatException) { }
                    _pos = marca;
                }

                var a = Expresion();
                var op = Actual;
                if (op is not ("<" or ">" or "<=" or ">=" or "=" or "<>"))
                    throw new FormatException("Falta el operador de comparación.");
                _pos++;
                var b = Expresion();

                return op switch
                {
                    "<" => v => a(v) < b(v),
                    ">" => v => a(v) > b(v),
                    "<=" => v => a(v) <= b(v),
                    ">=" => v => a(v) >= b(v),
                    "=" => v => a(v) == b(v),
                    _ => v => a(v) != b(v)
                };
            }
        }
    }
}
