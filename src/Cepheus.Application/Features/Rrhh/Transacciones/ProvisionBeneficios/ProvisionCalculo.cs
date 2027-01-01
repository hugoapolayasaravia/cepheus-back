using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo;
using Cepheus.Domain.Rrhh.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.ProvisionBeneficios
{
    internal enum Beneficio { Cts, Vacaciones, Gratificacion }

    internal sealed record FormulaProvision(Beneficio Beneficio, FormulaPlanilla Formula, ExpresionPlanilla Expresion);

    /// <summary>
    /// Fórmulas de provisión (tipo de fórmula 001) y variables que usan, tomadas de la planilla del mes
    /// (legacy: pl_sp_provision_beneficios_sociales).
    /// </summary>
    internal static class ProvisionCalculo
    {
        public const string TipoFormulaProvision = "001";

        private static readonly string[] Comisiones = { "A0015" };
        private static readonly string[] AsignacionFamiliar = { "A0002" };
        private static readonly string[] Bonificaciones = { "A0006", "A0007", "A0008", "A0009", "A0010", "A0068" };
        private static readonly string[] HorasExtra = { "A0029", "A0030", "A0032", "A0033", "A0034", "A0035", "A0036", "A0037", "A0062" };
        private static readonly string[] Guardia = { "A0005" };

        public static Dictionary<string, decimal> Variables(decimal sueldoBasico, IReadOnlyDictionary<string, decimal> conceptos)
        {
            decimal Suma(string[] codigos) => codigos.Sum(c => conceptos.TryGetValue(c, out var v) ? v : 0m);
            return new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                ["SBA"] = sueldoBasico,
                ["COM"] = Suma(Comisiones),
                ["AFA"] = Suma(AsignacionFamiliar),
                ["BON"] = Suma(Bonificaciones),
                ["HEX"] = Suma(HorasExtra),
                ["GLM"] = Suma(Guardia)
            };
        }

        public static async Task<List<FormulaProvision>> FormulasAsync(IUnitOfWork uow, string tipo, CancellationToken ct)
        {
            var formulas = await uow.Rrhh.Catalogos.FormulasPlanilla.Query().AsNoTracking()
                .Where(f => f.FormulaType == TipoFormulaProvision && f.TipoTrabajadorCode == tipo && f.IsActive)
                .OrderBy(f => f.Code)
                .ToListAsync(ct);
            if (formulas.Count == 0)
                throw new InvalidOperationException($"No hay fórmulas de provisión (tipo {TipoFormulaProvision}) para el tipo de trabajador {tipo}.");

            var resultado = new List<FormulaProvision>();
            foreach (var formula in formulas)
            {
                var nombre = formula.Name.ToUpperInvariant();
                Beneficio beneficio;
                if (nombre.Contains("CTS")) beneficio = Beneficio.Cts;
                else if (nombre.Contains("VACAC")) beneficio = Beneficio.Vacaciones;
                else if (nombre.Contains("IFICACION") || nombre.Contains("GRATIF")) beneficio = Beneficio.Gratificacion;
                else throw new InvalidOperationException(
                    $"La fórmula {formula.Code} «{formula.Name}» debe indicar en su nombre CTS, VACACIONES o GRATIFICACION.");

                if (resultado.Any(r => r.Beneficio == beneficio))
                    throw new InvalidOperationException($"Hay más de una fórmula de provisión de {beneficio} para el tipo de trabajador {tipo}.");

                ExpresionPlanilla expresion;
                try { expresion = ExpresionPlanilla.Compilar(formula.Expression); }
                catch (FormatException ex)
                {
                    throw new InvalidOperationException($"La fórmula {formula.Code} no es válida: {ex.Message}");
                }

                var desconocidas = expresion.Variables.Except(Variables(0m, new Dictionary<string, decimal>()).Keys, StringComparer.OrdinalIgnoreCase).ToList();
                if (desconocidas.Count > 0)
                    throw new InvalidOperationException($"La fórmula {formula.Code} usa variables no disponibles en la provisión: {string.Join(", ", desconocidas)}.");

                resultado.Add(new FormulaProvision(beneficio, formula, expresion));
            }
            return resultado;
        }
    }
}
