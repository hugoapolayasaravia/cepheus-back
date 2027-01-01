using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Maestros.PeriodosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosNotaIngreso.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Maestros;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;

namespace Cepheus.Application.Features.Rrhh.Transacciones.AsientoPlanilla
{
    public sealed class AsientoPlanillaArmado
    {
        public AsientoContable? Asiento { get; set; }
        public List<string> Errores { get; } = new();
        public Dictionary<string, string> NombresCuenta { get; } = new(StringComparer.Ordinal);
        public int Personas { get; set; }
    }

    /// <summary>
    /// Arma el asiento de la planilla de un periodo (semana o mes) y tipo de trabajador con la plantilla activa del proceso
    /// PlanillaSemanal (legacy: pl_sp_asientos_planilla). No graba nada; junta todos los problemas en Errores.
    ///
    /// Reglas que conserva del legacy:
    ///   - Ingresos al Debe y descuentos al Haber con la cuenta del concepto; si el concepto no tiene cuenta, con la
    ///     cuenta de la distribución contable del trabajador, repartido por porcentaje.
    ///   - Aportes: gasto en la distribución del trabajador y por pagar en la cuenta del concepto.
    ///   - Neto por pagar = ingresos - descuentos, en una línea.
    ///   - Se agrupa por planta, cuenta y anexo, y después se generan las cuentas de destino.
    /// </summary>
    public static class AsientoPlanillaBuilder
    {
        private sealed record Destino(string Cuenta, string Planta);

        public static async Task<AsientoPlanillaArmado> BuildAsync(
            IUnitOfWork uow, int year, string weekCode, string tipoTrabajadorCode, string numero, CancellationToken ct)
        {
            var armado = new AsientoPlanillaArmado();
            var errores = armado.Errores;
            var week = weekCode.Trim();
            var tipo = tipoTrabajadorCode.Trim().ToUpperInvariant();

            PeriodoPlanilla periodo;
            try
            {
                periodo = await PeriodoPlanilla.ResolverAsync(uow, year, week, tipo, ct);
            }
            catch (KeyNotFoundException ex)
            {
                errores.Add(ex.Message);
                return armado;
            }

            var tipoNombre = await uow.Rrhh.Catalogos.TiposTrabajador.Query().AsNoTracking()
                .Where(t => t.Code == tipo).Select(t => t.Name).FirstOrDefaultAsync(ct) ?? tipo;

            var planillas = await uow.Rrhh.Transacciones.PlanillasTrabajador.Query().AsNoTracking()
                .Include(p => p.Lineas)
                .Where(p => p.Year == year && p.WeekCode == week && p.TipoTrabajadorCode == tipo)
                .OrderBy(p => p.TrabajadorCode)
                .ToListAsync(ct);
            armado.Personas = planillas.Count;
            if (planillas.Count == 0)
            {
                errores.Add("No hay planilla procesada para ese periodo y tipo de trabajador.");
                return armado;
            }

            var plantilla = await uow.Contabilidad.Maestros.PlantillasAsiento.Query().AsNoTracking()
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => p.Process == ProcesoAsiento.PlanillaSemanal && p.IsActive, ct);
            if (plantilla is null)
            {
                errores.Add("No existe una plantilla de asiento activa para el proceso PlanillaSemanal.");
                return armado;
            }

            var plantaFija = (plantilla.PlantaCode ?? string.Empty).Trim();
            if (plantaFija.Length == 0) errores.Add($"La plantilla {plantilla.Code} no tiene planta.");

            PlantillaAsientoLinea? Linea(ConceptoAsiento concepto)
            {
                var lineas = plantilla.Lines.Where(l => l.Concept == concepto).ToList();
                var linea = lineas.FirstOrDefault(l => string.Equals(l.WorkerTypeCode?.Trim(), tipo, StringComparison.OrdinalIgnoreCase))
                            ?? lineas.FirstOrDefault(l => string.IsNullOrWhiteSpace(l.WorkerTypeCode));
                if (linea is null) errores.Add($"La plantilla {plantilla.Code} no tiene línea {concepto} para el tipo de trabajador {tipo}.");
                return linea;
            }

            var ingreso = Linea(ConceptoAsiento.PlanillaIngreso);
            var descuento = Linea(ConceptoAsiento.PlanillaDescuento);
            var gasto = Linea(ConceptoAsiento.PlanillaAporteGasto);
            var porPagar = Linea(ConceptoAsiento.PlanillaAportePorPagar);
            var neto = Linea(ConceptoAsiento.PlanillaNeto);
            if (errores.Count > 0) return armado;

            var conceptos = (await uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query().AsNoTracking()
                    .Where(c => c.TipoTrabajadorCode == tipo)
                    .ToListAsync(ct))
                .ToDictionary(c => c.ConceptoCode.Trim(), c => (
                    Cuenta: (c.AccountCode ?? string.Empty).Trim(),
                    Anexo: (c.AnnexCode ?? string.Empty).Trim()));

            var codigos = planillas.Select(p => p.TrabajadorCode).ToList();
            var distribucion = (await uow.Rrhh.Maestros.TrabajadorContables.Query().AsNoTracking()
                    .Where(d => codigos.Contains(d.TrabajadorCode) && d.IsActive && d.Porcentaje > 0)
                    .ToListAsync(ct))
                .GroupBy(d => d.TrabajadorCode.Trim())
                .ToDictionary(g => g.Key, g => g.OrderBy(d => d.NumeroItem).ToList());

            var cargos = new Dictionary<ClaveAsientoRrhh, (decimal Cargo, decimal Abono)>();

            void Sumar(PlantillaAsientoLinea tl, string planta, string cuenta, string anexo, decimal importe, NaturalezaAsiento naturaleza)
            {
                var clave = new ClaveAsientoRrhh(planta, cuenta, string.Empty,
                    tl.AnnexSource == OrigenAnexoAsiento.ConceptoTrabajador ? anexo : string.Empty,
                    tl.AccountingType, tl.IsDestination);
                cargos.TryGetValue(clave, out var actual);
                cargos[clave] = naturaleza == NaturalezaAsiento.Debe
                    ? (actual.Cargo + importe, actual.Abono)
                    : (actual.Cargo, actual.Abono + importe);
            }

            var sinDistribucion = new List<string>();
            var sinCuenta = new SortedSet<string>(StringComparer.Ordinal);
            var totalNeto = 0m;

            foreach (var persona in planillas)
            {
                var codigo = persona.TrabajadorCode.Trim();
                if (!distribucion.TryGetValue(codigo, out var partes)
                    || Math.Abs(partes.Sum(d => d.Porcentaje) - 100m) > 0.001m
                    || partes.Any(d => (d.CuentaContable ?? string.Empty).Trim().Length == 0 || string.IsNullOrWhiteSpace(d.PlantaCode)))
                {
                    sinDistribucion.Add(codigo);
                    continue;
                }

                foreach (var linea in persona.Lineas)
                {
                    var concepto = linea.ConceptoCode.Trim();
                    var clase = concepto.Substring(0, 1);
                    conceptos.TryGetValue(concepto, out var cfg);
                    var cuentaConcepto = cfg.Cuenta ?? string.Empty;
                    var anexo = cfg.Anexo ?? string.Empty;

                    foreach (var parte in partes)
                    {
                        var importe = Math.Round(linea.Amount * parte.Porcentaje / 100m, 2, MidpointRounding.AwayFromZero);
                        if (importe == 0) continue;

                        var propia = new Destino(parte.CuentaContable!.Trim(), parte.PlantaCode!.Trim());

                        Destino? Resolver(PlantillaAsientoLinea tl, bool conDistribucion)
                        {
                            if (tl.AccountSource == OrigenCuentaAsiento.DistribucionTrabajador) return propia;
                            if (tl.AccountSource == OrigenCuentaAsiento.Fija) return new Destino((tl.AccountCode ?? string.Empty).Trim(), plantaFija);
                            if (cuentaConcepto.Length == 8) return new Destino(cuentaConcepto, plantaFija);
                            if (conDistribucion) return propia;
                            sinCuenta.Add(concepto);
                            return null;
                        }

                        if (clase == "A" || clase == "C")
                        {
                            var tl = clase == "A" ? ingreso! : descuento!;
                            var d = Resolver(tl, true)!;
                            Sumar(tl, d.Planta, d.Cuenta, anexo, importe, tl.Nature);
                            totalNeto += clase == "A" ? importe : -importe;
                        }
                        else if (clase == "P")
                        {
                            var dg = Resolver(gasto!, true)!;
                            var dp = Resolver(porPagar!, false);
                            if (dp is null) continue;
                            Sumar(gasto!, dg.Planta, dg.Cuenta, anexo, importe, gasto!.Nature);
                            Sumar(porPagar!, dp.Planta, dp.Cuenta, anexo, importe, porPagar!.Nature);
                        }
                    }
                }
            }

            if (sinDistribucion.Count > 0)
            {
                errores.Add($"Trabajadores sin distribución contable completa (cuenta, planta y 100%): {sinDistribucion.Count} — "
                            + string.Join(", ", sinDistribucion.Take(20)) + (sinDistribucion.Count > 20 ? "…" : string.Empty));
            }
            foreach (var concepto in sinCuenta)
            {
                errores.Add($"El concepto de aporte {concepto} no tiene cuenta contable para el tipo de trabajador {tipo}.");
            }

            if (totalNeto != 0)
            {
                // Neto negativo (más descuentos que ingresos): se invierte la naturaleza.
                var naturaleza = totalNeto > 0 ? neto!.Nature
                    : neto!.Nature == NaturalezaAsiento.Debe ? NaturalezaAsiento.Haber : NaturalezaAsiento.Debe;
                Sumar(neto, plantaFija, (neto.AccountCode ?? string.Empty).Trim(), string.Empty, Math.Abs(totalNeto), naturaleza);
            }

            if (cargos.Count == 0)
            {
                if (errores.Count == 0) errores.Add("La planilla no tiene importes para generar el asiento.");
                return armado;
            }

            var descripcion = $"PLANILLA DE {tipoNombre.Trim().ToUpperInvariant()} {(periodo.Mensual ? "MENSUAL" : "SEMANAL")} {week} - {year}";
            await AsientoRrhhEnsamblado.CompletarAsync(
                uow, armado, plantilla, cargos, periodo.EndDate.Date, descripcion, numero, ct);
            return armado;
        }
    }
}
