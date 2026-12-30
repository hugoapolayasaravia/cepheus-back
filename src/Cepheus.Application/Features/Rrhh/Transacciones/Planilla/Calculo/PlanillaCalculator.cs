namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo
{
    /// <summary>Tipo de concepto, como en el legacy: A = ingreso, C = descuento, P = aporte del empleador.</summary>
    public static class TipoConceptoPlanilla
    {
        public const string Ingreso = "A";
        public const string Descuento = "C";
        public const string Aporte = "P";
    }

    /// <summary>Concepto asignado a una persona: por fórmula o con un importe digitado.</summary>
    public sealed record ConceptoAsignado(
        string Type,
        string Code,
        string? FormulaCode,      // null = importe manual
        decimal ManualAmount);

    /// <summary>Base a la que un concepto de ingreso está afecto (legacy: mconceptos_det).</summary>
    public sealed record Afectacion(
        string ConceptCode,
        string BaseCode,          // cod_afecto_tta
        string Side);             // E = aporte del empleador, T = descuento del trabajador

    /// <summary>Variable que suma los importes de varios conceptos (legacy: variables tipo 003).</summary>
    public sealed record VariableSuma(string Name, string ConceptType, IReadOnlyCollection<string> ConceptCodes);

    /// <summary>Variable calculada a partir de otras (legacy: variables tipo 002).</summary>
    public sealed record VariableExpresion(string Name, ExpresionPlanilla Expression);

    public sealed record ConfiguracionPlanilla(
        IReadOnlyDictionary<string, ExpresionPlanilla> Formulas,     // por código de fórmula
        IReadOnlyList<Afectacion> Afectaciones,
        IReadOnlyList<VariableSuma> Sumas,
        IReadOnlyList<VariableExpresion> Expresiones);

    public sealed record LineaPlanilla(string Type, string Code, decimal Amount);

    public sealed record ResultadoPlanilla(
        IReadOnlyList<LineaPlanilla> Lineas,
        decimal Ingresos,
        decimal Descuentos,
        decimal Aportes,
        IReadOnlyDictionary<string, decimal> Variables,
        decimal AfectoQuinta);

    /// <summary>
    /// Calcula la planilla de una persona con el mismo orden que el legacy
    /// (pl_sp_carga_variables_formula_pago_planilla): primero los ingresos; con ellos se obtienen las bases
    /// afectas; después los descuentos y los aportes. Es una función pura.
    /// </summary>
    public static class PlanillaCalculator
    {
        private const string BaseQuinta = "0034";

        // Variable -> (base de afectación, lado), tal como las arma el legacy.
        private static readonly (string Variable, string Base, string Side)[] Bases =
        {
            ("TSC", "0005", "E"),   // SCTR
            ("TAF", "0009", "T"),   // AFP
            ("TON", "0025", "T"),   // ONP
            ("TSN", "0006", "E"),   // SENATI
            ("TES", "0001", "E"),   // ESSALUD
        };

        /// <param name="datos">Variables propias de la persona en el periodo (HOR, SBA, AOA, ...).</param>
        public static ResultadoPlanilla Calcular(
            ConfiguracionPlanilla config,
            IReadOnlyDictionary<string, decimal> datos,
            IReadOnlyList<ConceptoAsignado> conceptos,
            Func<IReadOnlyDictionary<string, decimal>, decimal>? quinta = null)
        {
            var variables = new Dictionary<string, decimal>(datos, StringComparer.Ordinal);
            var importes = new Dictionary<(string Type, string Code), decimal>();
            foreach (var c in conceptos)
                importes[(c.Type, c.Code)] = c.FormulaCode is null ? Redondear(c.ManualAmount) : 0m;

            decimal Valor(string name) => variables.TryGetValue(name, out var v) ? v : 0m;

            void Totales()
            {
                foreach (var (variable, baseCode, side) in Bases)
                {
                    var codes = config.Afectaciones
                        .Where(a => a.BaseCode == baseCode && a.Side == side)
                        .Select(a => a.ConceptCode)
                        .ToHashSet();
                    variables[variable] = importes
                        .Where(i => i.Key.Type == TipoConceptoPlanilla.Ingreso && codes.Contains(i.Key.Code))
                        .Sum(i => i.Value);
                }

                // Seguro de invalidez: con tope.
                var limite = Valor("LSI");
                variables["TSI"] = Valor("TAF") > limite ? limite : Valor("TAF");

                variables["TIN"] = importes.Where(i => i.Key.Type == TipoConceptoPlanilla.Ingreso).Sum(i => i.Value);
                variables["TDC"] = importes.Where(i => i.Key.Type == TipoConceptoPlanilla.Descuento).Sum(i => i.Value);

                foreach (var s in config.Sumas)
                {
                    variables[s.Name] = importes
                        .Where(i => i.Key.Type == s.ConceptType && s.ConceptCodes.Contains(i.Key.Code))
                        .Sum(i => i.Value);
                }

                foreach (var e in config.Expresiones)
                    variables[e.Name] = e.Expression.Evaluar(Valor);
            }

            void Aplicar(string type)
            {
                foreach (var c in conceptos.Where(c => c.Type == type && c.FormulaCode is not null)
                             .OrderBy(c => c.FormulaCode, StringComparer.Ordinal))
                {
                    if (!config.Formulas.TryGetValue(c.FormulaCode!, out var formula))
                        throw new InvalidOperationException($"El concepto {c.Type}-{c.Code} usa la fórmula {c.FormulaCode}, que no existe.");
                    importes[(c.Type, c.Code)] = Redondear(formula.Evaluar(Valor));
                }
            }

            Totales();
            Aplicar(TipoConceptoPlanilla.Ingreso);
            Totales();

            // Ingresos afectos a quinta categoría, por concepto (afectación 0034 del trabajador).
            var codigosQuinta = config.Afectaciones
                .Where(a => a.BaseCode == BaseQuinta && a.Side == "T")
                .Select(a => a.ConceptCode)
                .ToHashSet();
            var afectos = importes
                .Where(i => i.Key.Type == TipoConceptoPlanilla.Ingreso && codigosQuinta.Contains(i.Key.Code))
                .ToDictionary(i => i.Key.Code, i => i.Value);
            // Si no se digitó la retención como novedad, se calcula.
            if (quinta is not null && !datos.ContainsKey("T5T"))
                variables["T5T"] = quinta(afectos);

            Aplicar(TipoConceptoPlanilla.Descuento);
            Aplicar(TipoConceptoPlanilla.Aporte);

            var lineas = importes.Where(i => i.Value != 0)
                .Select(i => new LineaPlanilla(i.Key.Type, i.Key.Code, i.Value))
                .OrderBy(l => l.Type, StringComparer.Ordinal).ThenBy(l => l.Code, StringComparer.Ordinal)
                .ToList();

            decimal Total(string type) => lineas.Where(l => l.Type == type).Sum(l => l.Amount);

            return new ResultadoPlanilla(
                lineas,
                Total(TipoConceptoPlanilla.Ingreso),
                Total(TipoConceptoPlanilla.Descuento),
                Total(TipoConceptoPlanilla.Aporte),
                variables,
                afectos.Values.Sum());
        }

        private static decimal Redondear(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
