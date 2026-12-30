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
    /// Arma el asiento de la planilla de una semana y tipo de trabajador con la plantilla activa del proceso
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

        private sealed record Clave(string Planta, string Cuenta, string AnexoTipo, string Anexo, TipoContabilidad Tipo, bool EsDestino);

        public static async Task<AsientoPlanillaArmado> BuildAsync(
            IUnitOfWork uow, int year, string weekCode, string tipoTrabajadorCode, string numero, CancellationToken ct)
        {
            var armado = new AsientoPlanillaArmado();
            var errores = armado.Errores;
            var week = weekCode.Trim();
            var tipo = tipoTrabajadorCode.Trim().ToUpperInvariant();

            if (await PeriodoPlanilla.EsMensualAsync(uow, tipo, ct))
            {
                errores.Add("El asiento contable de la planilla mensual todavía no está disponible.");
                return armado;
            }

            var semana = await uow.Rrhh.Catalogos.SemanasPlanilla.Query().AsNoTracking()
                .FirstOrDefaultAsync(s => s.Year == year && s.Code == week, ct);
            if (semana is null)
            {
                errores.Add($"La semana {week} del año {year} no existe.");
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
                errores.Add("No hay planilla procesada para esa semana y tipo de trabajador.");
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

            var cargos = new Dictionary<Clave, (decimal Cargo, decimal Abono)>();
            var anexoConcepto = new List<(Clave Clave, string Anexo)>();

            void Sumar(PlantillaAsientoLinea tl, string planta, string cuenta, string anexo, decimal importe, NaturalezaAsiento naturaleza)
            {
                var clave = new Clave(planta, cuenta, string.Empty,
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

            // Cuentas, anexos y plantas.
            var codigosCuenta = cargos.Keys.Select(k => k.Cuenta).Distinct().ToList();
            var cuentas = (await uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                    .Where(c => codigosCuenta.Contains(c.Code)).ToListAsync(ct))
                .ToDictionary(c => c.Code.Trim());
            var plantasUsadas = cargos.Keys.Select(k => k.Planta).Distinct().ToList();
            var plantas = (await uow.Comunes.Plantas.Query().AsNoTracking()
                    .Where(p => plantasUsadas.Contains(p.Code)).ToListAsync(ct))
                .ToDictionary(p => p.Code.Trim());

            foreach (var cuenta in codigosCuenta.OrderBy(c => c))
            {
                if (!cuentas.TryGetValue(cuenta, out var c)) errores.Add($"La cuenta {cuenta} no está registrada en el plan de cuentas.");
                else if (!c.IsActive) errores.Add($"La cuenta {cuenta} está inactiva.");
                else armado.NombresCuenta[cuenta] = c.Name;
            }
            foreach (var planta in plantasUsadas.OrderBy(p => p))
            {
                if (!plantas.TryGetValue(planta, out var p)) errores.Add($"La planta {planta} no está registrada.");
                else if (!p.IsActive) errores.Add($"La planta {planta} está inactiva.");
            }

            // El anexo solo se informa si la cuenta exige tipo de anexo (mismo criterio que el motor de plantillas).
            var final = new Dictionary<Clave, (decimal Cargo, decimal Abono)>();
            foreach (var (clave, importes) in cargos)
            {
                var tipoAnexo = cuentas.TryGetValue(clave.Cuenta, out var c) ? (c.TipoAnexoCode ?? string.Empty).Trim() : string.Empty;
                var nueva = tipoAnexo.Length == 3 && clave.Anexo.Length > 0
                    ? clave with { AnexoTipo = tipoAnexo }
                    : clave with { AnexoTipo = string.Empty, Anexo = string.Empty };
                if (tipoAnexo.Length == 3 && clave.Anexo.Length == 0)
                {
                    errores.Add($"La cuenta {clave.Cuenta} exige anexo y el concepto no lo tiene.");
                }
                final.TryGetValue(nueva, out var actual);
                final[nueva] = (actual.Cargo + importes.Cargo, actual.Abono + importes.Abono);
            }

            foreach (var (tipoAnexo, anexo) in final.Keys.Where(k => k.Anexo.Length > 0)
                         .Select(k => (k.AnexoTipo, k.Anexo)).Distinct().ToList())
            {
                var registro = await uow.Contabilidad.Maestros.Anexos.Query().AsNoTracking()
                    .FirstOrDefaultAsync(a => a.TipoAnexoCode == tipoAnexo && a.Code == anexo, ct);
                if (registro is null)
                {
                    errores.Add($"El anexo {anexo} no está registrado en el tipo de anexo {tipoAnexo}.");
                }
                else if (final.Keys.Any(k => k.Anexo == anexo && k.AnexoTipo == tipoAnexo && k.Cuenta.StartsWith('9')
                             && cuentas.TryGetValue(k.Cuenta, out var c)
                             && ((c.LinkAccount1Code ?? string.Empty).Trim().Length != 8 || (c.LinkAccount2Code ?? string.Empty).Trim().Length != 8))
                         && ((registro.LinkAccount1Code ?? string.Empty).Trim().Length != 8 || (registro.LinkAccount2Code ?? string.Empty).Trim().Length != 8))
                {
                    errores.Add($"El anexo {anexo} del tipo {tipoAnexo} no tiene cuentas de enlace (destino).");
                }
            }

            var fecha = semana.EndDate.Date;
            var anio = fecha.Year.ToString("0000");
            var mes = fecha.Month.ToString("00");
            try
            {
                await PeriodoContableRules.EnsureOpenAsync(uow, anio, mes, ct);
            }
            catch (InvalidOperationException ex)
            {
                errores.Add(ex.Message);
            }

            var dia = DateOnly.FromDateTime(fecha);
            var venta = await uow.Comunes.TiposCambio.Query().AsNoTracking()
                .Where(t => t.MonedaCode == "USD" && t.Date == dia)
                .Select(t => (decimal?)t.SellRate)
                .FirstOrDefaultAsync(ct) ?? 0m;
            if (venta <= 0) errores.Add($"No hay tipo de cambio del dólar registrado para el {fecha:dd/MM/yyyy}.");

            var descripcion = $"PLANILLA DE {tipoNombre.Trim().ToUpperInvariant()} SEMANAL {week} - {year}";
            var asiento = new AsientoContable
            {
                Anio = anio,
                Mes = mes,
                TipoAsientoCode = plantilla.TipoAsientoCode,
                Numero = numero,
                Descripcion = AsientoNotaIngresoRules.Truncate(descripcion, 500),
                FechaProceso = fecha,
                TipoCambio = venta,
                Estado = EstadoAsiento.Pendiente,
                Origen = OrigenAsiento.Planilla
            };

            var item = 0;
            foreach (var (clave, importes) in final
                         .OrderBy(x => x.Key.Planta, StringComparer.Ordinal)
                         .ThenBy(x => x.Key.Cuenta, StringComparer.Ordinal)
                         .ThenBy(x => x.Key.Anexo, StringComparer.Ordinal))
            {
                asiento.Detalles.Add(new AsientoContableDetalle
                {
                    Anio = anio,
                    Mes = mes,
                    TipoAsientoCode = plantilla.TipoAsientoCode,
                    Numero = numero,
                    ItemNumber = ++item,
                    PlantaCode = clave.Planta,
                    EsDestino = clave.EsDestino,
                    Descripcion = AsientoNotaIngresoRules.Truncate(descripcion, AsientoNotaIngresoRules.DescripcionLineaMax),
                    CuentaContableCode = clave.Cuenta,
                    AnexoTipoCode = clave.Anexo.Length > 0 ? clave.AnexoTipo : null,
                    AnexoCode = clave.Anexo.Length > 0 ? clave.Anexo : null,
                    CargoSol = importes.Cargo,
                    AbonoSol = importes.Abono,
                    TipoContabilidad = clave.Tipo,
                    PlantaEjecutoraCode = clave.Planta
                });
            }

            if (errores.Count == 0)
            {
                try
                {
                    await AsientoDestinoGenerator.ApplyAsync(uow, asiento, ct);
                    foreach (var codigo in asiento.Detalles.Select(d => d.CuentaContableCode).Distinct().ToList())
                    {
                        if (armado.NombresCuenta.ContainsKey(codigo)) continue;
                        armado.NombresCuenta[codigo] = await uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                            .Where(c => c.Code == codigo).Select(c => c.Name).FirstOrDefaultAsync(ct) ?? string.Empty;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    errores.Add(ex.Message);
                }
            }

            AsientoCuadre.Totalize(asiento);
            if (errores.Count == 0 && asiento.TotalCargosSol != asiento.TotalAbonosSol)
            {
                errores.Add($"El asiento no cuadra: Debe {asiento.TotalCargosSol:N2} y Haber {asiento.TotalAbonosSol:N2}.");
            }

            armado.Asiento = asiento;
            return armado;
        }
    }
}
