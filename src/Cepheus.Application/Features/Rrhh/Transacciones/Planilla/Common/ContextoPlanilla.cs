using System.Text.RegularExpressions;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo;
using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common
{
    /// <summary>
    /// Carga los parámetros vigentes en una semana (fórmulas, variables, controles fijos y tasas AFP) y arma las
    /// variables propias de cada persona.
    /// </summary>
    internal sealed class ContextoPlanilla
    {
        // Código del control fijo que alimenta cada variable (legacy: tcontrol_fijo).
        private const string CtlEssalud = "001", CtlOnp = "004", CtlIes = "005", CtlSenati = "008",
            CtlTopeSeguro = "009", CtlRemuneracionMinima = "015";

        // Tipo de SCTR -> (control de salud, control de pensión).
        private static readonly Dictionary<string, (string Salud, string Pension)> Sctr = new()
        {
            ["001"] = ("007", "016"),
            ["002"] = ("010", "017"),
            ["003"] = ("014", "018"),
        };

        private readonly Dictionary<string, decimal> _controles;
        private readonly Dictionary<string, AfpTasa> _tasas;

        public ConfiguracionPlanilla Configuracion { get; }

        private ContextoPlanilla(
            ConfiguracionPlanilla configuracion,
            Dictionary<string, decimal> controles,
            Dictionary<string, AfpTasa> tasas)
        {
            Configuracion = configuracion;
            _controles = controles;
            _tasas = tasas;
        }

        public static async Task<ContextoPlanilla> CargarAsync(
            IUnitOfWork uow, PeriodoPlanilla periodo, IReadOnlyCollection<string> formulaCodes, CancellationToken ct)
        {
            var formulas = (await uow.Rrhh.Catalogos.FormulasPlanilla.Query().AsNoTracking()
                    .Where(f => formulaCodes.Contains(f.Code))
                    .Select(f => new { f.Code, f.Name, f.Expression })
                    .ToListAsync(ct))
                .ToDictionary(f => f.Code, f => Compilar(f.Expression, $"la fórmula {f.Code} ({f.Name})"));

            var afectaciones = (await uow.Rrhh.Catalogos.ConceptosAfectaciones.Query().AsNoTracking()
                    .Where(a => a.IsActive)
                    .Select(a => new { a.ConceptoCode, a.AfectoConceptoCode, a.Side })
                    .ToListAsync(ct))
                .Where(a => a.ConceptoCode.StartsWith(TipoConceptoPlanilla.Ingreso))
                .Select(a => new Afectacion(a.ConceptoCode[1..], a.AfectoConceptoCode[1..], a.Side))
                .ToList();

            var variables = await uow.Rrhh.Catalogos.VariablesPlanilla.Query().AsNoTracking()
                .Where(v => v.IsActive && (v.Kind == "A" || v.Kind == "C"))
                .OrderBy(v => v.Code)
                .Select(v => new { v.Code, v.Kind, v.ConceptType, v.Definition })
                .ToListAsync(ct);

            var sumas = variables
                .Where(v => v.Kind == "A" && v.ConceptType != null && v.Definition != null)
                .Select(v => new VariableSuma(
                    v.Code.Trim(),
                    v.ConceptType!.Trim(),
                    Regex.Matches(v.Definition!, @"\d{4}").Select(m => m.Value).ToHashSet()))
                .ToList();

            var expresiones = variables
                .Where(v => v.Kind == "C" && !string.IsNullOrWhiteSpace(v.Definition))
                .Select(v => new VariableExpresion(v.Code.Trim(), Compilar(v.Definition!, $"la variable {v.Code}")))
                .ToList();

            // Controles y tasas se eligen por su vigencia: la marca «activo» solo señala el valor actual (legacy), y
            // filtrar por ella dejaba sin datos a los periodos anteriores.
            var controles = (await uow.Rrhh.Catalogos.ControlesFijosValores.Query().AsNoTracking()
                    .Where(c => c.ValidFrom <= periodo.EndDate)
                    .Select(c => new { c.ControlFijoCode, c.Value, c.ValidFrom, c.IsActive })
                    .ToListAsync(ct))
                .GroupBy(c => c.ControlFijoCode)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.ValidFrom).ThenByDescending(c => c.IsActive).First().Value);

            var tasas = (await uow.Rrhh.Catalogos.AfpTasas.Query().AsNoTracking()
                    .Where(t => t.ValidFrom <= periodo.EndDate
                                && (t.ValidTo == null || t.ValidTo >= periodo.StartDate))
                    .ToListAsync(ct))
                .GroupBy(t => t.AfpCode)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(t => t.ValidFrom).ThenByDescending(t => t.IsActive).First());

            return new ContextoPlanilla(
                new ConfiguracionPlanilla(formulas, afectaciones, sumas, expresiones), controles, tasas);
        }

        private static ExpresionPlanilla Compilar(string texto, string origen)
        {
            try
            {
                return ExpresionPlanilla.Compilar(texto);
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException($"No se puede interpretar {origen}: {ex.Message}");
            }
        }

        private decimal Control(string code) => _controles.GetValueOrDefault(code);

        /// <summary>Variables de una persona. Las novedades de la semana se aplican al final.</summary>
        public Dictionary<string, decimal> Variables(PersonaPlanilla p, IReadOnlyDictionary<string, decimal> novedades)
        {
            var v = new Dictionary<string, decimal>(StringComparer.Ordinal)
            {
                ["SBA"] = p.SueldoBasico,
                ["AFA"] = p.Hijos >= 1 ? 1 : 0,
                ["ESV"] = p.EssaludVida ? 1 : 0,
                ["SND"] = p.Sindicalizado ? 1 : 0,
                ["TNO"] = p.HorarioNocturno ? 1 : 0,
                ["HOR"] = p.Horas?.OrdinaryHours ?? 0,
                ["E25"] = p.Horas?.Overtime25Hours ?? 0,
                ["E35"] = p.Horas?.Overtime35Hours ?? 0,
                ["E40"] = p.Horas?.Overtime40Hours ?? 0,
                ["ED0"] = p.Horas?.RestHolidayHours ?? 0,
                ["DTR"] = p.Horas?.DaysWorked ?? 0,
                ["DOM"] = p.Horas?.Dominical ?? 0,
                ["ESS"] = Control(CtlEssalud) / 100,
                ["IES"] = Control(CtlIes) / 100,
                ["SEN"] = Control(CtlSenati) / 100,
                ["LSI"] = Control(CtlTopeSeguro),
                ["RMV"] = Control(CtlRemuneracionMinima),
            };

            if (p.SctrCode is { } sctr && Sctr.TryGetValue(sctr, out var ctl))
            {
                v["SCT"] = Control(ctl.Salud) / 100;
                v["SCP"] = Control(ctl.Pension) / 100;
            }

            // Quien tiene AFP aporta a la AFP; los demás, a la ONP.
            if (p.AfpCode is null)
            {
                v["ONP"] = Control(CtlOnp) / 100;
            }
            else
            {
                if (!_tasas.TryGetValue(p.AfpCode, out var t))
                    throw new InvalidOperationException(
                        $"La AFP {p.AfpCode} no tiene tasas vigentes en el periodo (trabajador {p.TrabajadorCode}).");
                v["AOA"] = t.MandatoryContribution / 100;
                v["SAF"] = t.DisabilityInsurance / 100;
                v["CVA"] = t.VariableCommission / 100;
                v["CFA"] = (t.FixedCommission ?? 0) / 100;
            }

            foreach (var (code, amount) in novedades)
                if (code.Length == 3) v[code] = amount;

            return v;
        }
    }
}
