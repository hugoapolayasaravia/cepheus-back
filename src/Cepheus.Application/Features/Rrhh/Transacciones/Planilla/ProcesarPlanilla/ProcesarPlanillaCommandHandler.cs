using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using Cepheus.Application.Features.Rrhh.Transacciones.Prestamos;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ProcesarPlanilla
{
    /// <summary>
    /// Calcula la planilla de la semana (o del mes, en los tipos mensuales) para un tipo de trabajador. Se puede
    /// volver a procesar: reemplaza lo calculado antes para ese periodo y ese tipo.
    /// </summary>
    public class ProcesarPlanillaCommandHandler
        : IRequestHandler<ProcesarPlanillaCommand, ProcesarPlanillaResult>
    {
        internal const string ConceptoQuinta = "C0034";

        private readonly IUnitOfWork _uow;

        public ProcesarPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ProcesarPlanillaResult> Handle(
            ProcesarPlanillaCommand request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();
            var semana = await PeriodoPlanilla.ResolverAsync(_uow, year, week, tipo, cancellationToken);
            var mensual = semana.Mensual;
            var periodo = mensual ? "El mes" : "La semana";
            var desde = semana.StartDate;
            var hasta = semana.EndDate;

            if (await _uow.Rrhh.Transacciones.PlanillaCierres.Query()
                    .AnyAsync(c => c.Year == year && c.WeekCode == week && c.TipoTrabajadorCode == tipo, cancellationToken))
                throw new InvalidOperationException($"{periodo} está cerrad{(mensual ? "o" : "a")}. Reábral{(mensual ? "o" : "a")} si necesita volver a procesar.");

            // Personal vigente en la semana, con su último dato laboral activo.
            var activos = _uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking().Where(l => l.IsActive);
            var codes = await activos
                .Where(l => l.TipoTrabajadorCode == tipo
                            && (l.FechaCese == null || l.FechaCese >= desde)
                            && (l.FechaIngreso == null || l.FechaIngreso <= hasta)
                            && !activos.Any(o => o.TrabajadorCode == l.TrabajadorCode && o.Id > l.Id))
                .Select(l => l.TrabajadorCode)
                .ToListAsync(cancellationToken);

            // El tareo es semanal: en la planilla mensual las horas extras se digitan como novedades.
            var horas = mensual
                ? new Dictionary<string, HorasSemanaTrabajador>()
                : (await _uow.Rrhh.Transacciones.HorasSemanaTrabajador.Query().AsNoTracking()
                        .Where(h => h.Year == year && h.WeekCode == week && codes.Contains(h.TrabajadorCode))
                        .ToListAsync(cancellationToken))
                    .ToDictionary(h => h.TrabajadorCode);

            var novedades = (await _uow.Rrhh.Transacciones.PlanillaNovedades.Query().AsNoTracking()
                    .Where(n => n.Year == year && n.WeekCode == week && codes.Contains(n.TrabajadorCode))
                    .ToListAsync(cancellationToken))
                .GroupBy(n => n.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g.ToDictionary(n => n.Code.Trim(), n => n.Amount));

            // Cuotas de préstamo de la semana. Las que la planilla descuenta alimentan PRS y PR1.
            var cuotas = await _uow.Rrhh.Transacciones.PrestamoCuotas.Query()
                .Include(c => c.Prestamo)
                .Where(c => c.Year == year && c.WeekCode == week && codes.Contains(c.Prestamo!.TrabajadorCode))
                .ToListAsync(cancellationToken);
            var porDescontar = cuotas
                .Where(c => !c.Descontada && !c.ACuenta && c.Monto > 0
                            && PrestamoRules.VariablePorOrigen.ContainsKey(c.Prestamo!.Origen))
                .ToList();
            var prestamos = porDescontar
                .GroupBy(c => c.Prestamo!.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g
                    .GroupBy(c => PrestamoRules.VariablePorOrigen[c.Prestamo!.Origen])
                    .ToDictionary(v => v.Key, v => v.Sum(c => c.Monto)));

            // En julio y diciembre entra la gratificación calculada en su pantalla (variable GTF).
            var gratificaciones = mensual && (week == "07" || week == "12")
                ? (await _uow.Rrhh.Transacciones.GratificacionesDetalle.Query().AsNoTracking()
                        .Where(d => d.Gratificacion.Year == year && d.Gratificacion.Month == week
                                    && d.Gratificacion.TipoTrabajadorCode == tipo)
                        .Select(d => new { d.TrabajadorCode, d.Importe })
                        .ToListAsync(cancellationToken))
                    .ToDictionary(d => d.TrabajadorCode, d => d.Importe)
                : new Dictionary<string, decimal>();

            if (!mensual && horas.Count == 0 && novedades.Count == 0)
                throw new InvalidOperationException(
                    "No hay horas ni novedades en la semana para ese tipo de trabajador. Calcule primero el tareo.");

            // En la semanal solo entra quien tiene tareo calculado o alguna novedad; en la mensual, todo el personal.
            var participantes = mensual
                ? codes
                : codes.Where(c => horas.ContainsKey(c) || novedades.ContainsKey(c) || prestamos.ContainsKey(c)).ToList();

            var asignaciones = await _uow.Rrhh.Transacciones.PlanillaConceptosFormulas.Query().AsNoTracking()
                .Where(a => a.TipoTrabajadorCode == tipo)
                .ToListAsync(cancellationToken);
            if (asignaciones.Count == 0)
                throw new InvalidOperationException("El tipo de trabajador no tiene conceptos con fórmula asignados.");

            var generales = asignaciones.Where(a => a.TrabajadorCode == null)
                .ToDictionary(a => a.ConceptoCode, a => a.FormulaCode);
            var propias = asignaciones.Where(a => a.TrabajadorCode != null)
                .GroupBy(a => a.TrabajadorCode!)
                .ToDictionary(g => g.Key, g => g.ToList());

            var contexto = await ContextoPlanilla.CargarAsync(
                _uow, semana,
                asignaciones.Where(a => a.FormulaCode != null).Select(a => a.FormulaCode!).Distinct().ToList(),
                cancellationToken);

            var personas = await PersonasAsync(participantes, horas, cancellationToken);

            var repo = _uow.Rrhh.Transacciones.PlanillasTrabajador;
            var existentes = (await repo.Query()
                    .Include(p => p.Lineas)
                    .Where(p => p.Year == year && p.WeekCode == week && p.TipoTrabajadorCode == tipo)
                    .ToListAsync(cancellationToken))
                .ToDictionary(p => p.TrabajadorCode);

            // Solo en la mensual: horas del periodo, fechas de ingreso y cese, y datos de quinta categoría.
            var horasPeriodo = 0m;
            var fechas = new Dictionary<string, (DateTime? Ingreso, DateTime? Cese)>();
            DatosQuinta? quinta = null;
            if (mensual)
            {
                horasPeriodo = await _uow.Rrhh.Catalogos.TiposPlanilla.Query().AsNoTracking()
                    .Where(t => t.Code == PeriodoPlanilla.TipoPlanillaMensual)
                    .Select(t => t.HoursPerPeriod)
                    .FirstOrDefaultAsync(cancellationToken);
                fechas = (await activos
                        .Where(l => participantes.Contains(l.TrabajadorCode))
                        .Select(l => new { l.Id, l.TrabajadorCode, l.FechaIngreso, l.FechaCese })
                        .ToListAsync(cancellationToken))
                    .GroupBy(l => l.TrabajadorCode)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(l => l.Id)
                        .Select(l => (l.FechaIngreso, l.FechaCese)).First());

                if (asignaciones.Any(a => a.ConceptoCode == ConceptoQuinta && a.FormulaCode != null))
                    quinta = await DatosQuinta.CargarAsync(_uow, semana, participantes, cancellationToken);
            }

            var fijos = (await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query().AsNoTracking()
                    .Where(c => c.TipoTrabajadorCode == tipo && c.IsFixedIncome)
                    .Select(c => c.ConceptoCode)
                    .ToListAsync(cancellationToken))
                .Where(c => c.StartsWith(TipoConceptoPlanilla.Ingreso))
                .Select(c => c[1..])
                .ToHashSet();

            var sinSueldo = new List<string>();
            var vigentes = new HashSet<string>();
            decimal ingresos = 0, descuentos = 0, aportes = 0;

            foreach (var persona in personas.OrderBy(p => p.TrabajadorCode))
            {
                if (persona.SueldoBasico <= 0)
                {
                    sinSueldo.Add(persona.TrabajadorCode);
                    continue;
                }

                var suyas = new Dictionary<string, decimal>(
                    novedades.GetValueOrDefault(persona.TrabajadorCode) ?? new Dictionary<string, decimal>());
                if (prestamos.TryGetValue(persona.TrabajadorCode, out var cuotasSemana))
                    foreach (var (variable, monto) in cuotasSemana) suyas[variable] = monto;

                // Una novedad GTF digitada a mano manda sobre el cálculo.
                if (gratificaciones.TryGetValue(persona.TrabajadorCode, out var gratificacion))
                    suyas.TryAdd("GTF", gratificacion);

                var formulas = new Dictionary<string, string?>(generales);
                if (propias.TryGetValue(persona.TrabajadorCode, out var cambios))
                    foreach (var c in cambios) formulas[c.ConceptoCode] = c.FormulaCode;

                // Un importe digitado manda sobre la fórmula del concepto.
                var conceptos = new Dictionary<string, ConceptoAsignado>();
                foreach (var (concepto, formula) in formulas)
                    if (formula is not null)
                        conceptos[concepto] = new ConceptoAsignado(concepto[..1], concepto[1..], formula, 0);
                foreach (var (code, amount) in suyas)
                    if (code.Length == 5)
                        conceptos[code] = new ConceptoAsignado(code[..1], code[1..], null, amount);

                var variables = contexto.Variables(persona, suyas);
                if (mensual)
                {
                    var (ingreso, cese) = fechas.GetValueOrDefault(persona.TrabajadorCode);
                    variables["HOR"] = horasPeriodo;
                    variables["DNL"] = ImporteNoLaborado(persona.SueldoBasico, ingreso, cese, desde, hasta);
                }

                var resultado = PlanillaCalculator.Calcular(
                    contexto.Configuracion, variables, conceptos.Values.ToList(),
                    quinta is null ? null : afectos => quinta.Retencion(persona.TrabajadorCode, afectos, fijos));

                if (resultado.Lineas.Count == 0) continue;

                if (!existentes.TryGetValue(persona.TrabajadorCode, out var planilla))
                {
                    planilla = new PlanillaTrabajador
                    {
                        Year = year,
                        WeekCode = week,
                        TrabajadorCode = persona.TrabajadorCode,
                        TipoTrabajadorCode = tipo
                    };
                    await repo.AddAsync(planilla, cancellationToken);
                }

                planilla.SueldoBasico = persona.SueldoBasico;
                planilla.AfpCode = persona.AfpCode;
                planilla.HorasOrdinarias = persona.Horas?.OrdinaryHours ?? 0;
                planilla.Horas25 = persona.Horas?.Overtime25Hours ?? 0;
                planilla.Horas35 = persona.Horas?.Overtime35Hours ?? 0;
                planilla.Horas40 = persona.Horas?.Overtime40Hours ?? 0;
                planilla.HorasDescanso = persona.Horas?.RestHolidayHours ?? 0;
                planilla.TotalIngresos = resultado.Ingresos;
                planilla.TotalDescuentos = resultado.Descuentos;
                planilla.TotalAportes = resultado.Aportes;
                planilla.Neto = resultado.Ingresos - resultado.Descuentos;
                planilla.AfectoQuinta = resultado.AfectoQuinta;
                Reemplazar(planilla, resultado.Lineas);

                vigentes.Add(persona.TrabajadorCode);
                ingresos += resultado.Ingresos;
                descuentos += resultado.Descuentos;
                aportes += resultado.Aportes;
            }

            // Quien ya no entra en el proceso deja de figurar.
            foreach (var sobrante in existentes.Values.Where(p => !vigentes.Contains(p.TrabajadorCode)))
                repo.Remove(sobrante);

            // Marca qué cuotas quedaron descontadas en este cálculo (el cierre las da por pagadas).
            var incluidas = porDescontar.Where(c => vigentes.Contains(c.Prestamo!.TrabajadorCode)).ToHashSet();
            foreach (var cuota in cuotas.Where(c => !c.Descontada))
                cuota.EnPlanilla = incluidas.Contains(cuota);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "Otro usuario procesó la planilla al mismo tiempo. Vuelva a procesar.");
            }

            return new ProcesarPlanillaResult(vigentes.Count, sinSueldo, ingresos, descuentos, aportes);
        }

        /// <summary>
        /// Parte del sueldo que no corresponde por haber ingresado o cesado dentro del mes. El mes completo vale
        /// 30 días; el incompleto, los días calendario trabajados.
        /// </summary>
        private static decimal ImporteNoLaborado(
            decimal sueldo, DateTime? ingreso, DateTime? cese, DateTime desde, DateTime hasta)
        {
            var inicio = ingreso is { } i && i.Date > desde ? i.Date : desde;
            var fin = cese is { } c && c.Date < hasta ? c.Date : hasta;
            if (inicio == desde && fin == hasta) return 0;

            var dias = Math.Clamp((fin - inicio).Days + 1, 0, 30);
            return sueldo - Math.Round(sueldo * dias / 30m, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>Actualiza las líneas existentes en su sitio (hay un índice único por concepto).</summary>
        private static void Reemplazar(PlanillaTrabajador planilla, IReadOnlyList<LineaPlanilla> lineas)
        {
            var nuevas = lineas.ToDictionary(l => l.Type + l.Code, l => l.Amount);

            foreach (var linea in planilla.Lineas.ToList())
            {
                if (nuevas.Remove(linea.ConceptoCode, out var amount)) linea.Amount = amount;
                else planilla.Lineas.Remove(linea);
            }

            foreach (var (code, amount) in nuevas)
                planilla.Lineas.Add(new PlanillaLinea { ConceptoCode = code, Amount = amount });
        }

        private async Task<List<PersonaPlanilla>> PersonasAsync(
            List<string> codes, Dictionary<string, HorasSemanaTrabajador> horas, CancellationToken ct)
        {
            var maestros = _uow.Rrhh.Maestros;

            var sueldos = (await maestros.TrabajadorRemuneracions.Query().AsNoTracking()
                    .Where(x => x.IsActive && codes.Contains(x.TrabajadorCode))
                    .ToListAsync(ct)).ToDictionary(x => x.TrabajadorCode);
            var pensiones = (await maestros.TrabajadorPensions.Query().AsNoTracking()
                    .Where(x => x.IsActive && codes.Contains(x.TrabajadorCode))
                    .ToListAsync(ct)).ToDictionary(x => x.TrabajadorCode);
            var seguros = (await maestros.TrabajadorSeguros.Query().AsNoTracking()
                    .Where(x => x.IsActive && codes.Contains(x.TrabajadorCode))
                    .ToListAsync(ct)).ToDictionary(x => x.TrabajadorCode);
            var sindicatos = (await maestros.TrabajadorSindicatos.Query().AsNoTracking()
                    .Where(x => x.IsActive && codes.Contains(x.TrabajadorCode))
                    .ToListAsync(ct)).ToDictionary(x => x.TrabajadorCode);
            var jornadas = (await maestros.TrabajadorJornadas.Query().AsNoTracking()
                    .Where(x => x.IsActive && codes.Contains(x.TrabajadorCode))
                    .ToListAsync(ct)).ToDictionary(x => x.TrabajadorCode);

            return codes.Select(code =>
            {
                sueldos.TryGetValue(code, out var r);
                pensiones.TryGetValue(code, out var p);
                seguros.TryGetValue(code, out var s);
                sindicatos.TryGetValue(code, out var si);
                jornadas.TryGetValue(code, out var j);

                return new PersonaPlanilla(
                    code,
                    r?.SueldoBasico ?? 0,
                    r?.HijosAsignacionFamiliar ?? 0,
                    string.IsNullOrWhiteSpace(p?.AfpCode) ? null : p!.AfpCode,
                    s?.SctrTipoCode,
                    s?.EssaludVida ?? false,
                    si?.Afiliado ?? false,
                    j?.HorarioNocturno ?? false,
                    horas.GetValueOrDefault(code));
            }).ToList();
        }
    }
}
