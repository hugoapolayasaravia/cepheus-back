using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Calculo;
using Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.Common;
using Cepheus.Domain.Rrhh.Catalogos;
using Cepheus.Domain.Rrhh.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common
{
    /// <summary>Horario y reglas de una persona en una semana.</summary>
    internal sealed record PersonaSemana(
        string HorarioCode,
        string HorarioName,
        bool HasMeals,
        int WeeklyLimitMinutes,
        IReadOnlyDictionary<int, HorarioDia> Dias,   // 1 = domingo ... 7 = sábado
        ReglasPersonalCalculo Reglas);

    /// <summary>
    /// Carga de una sola vez todo lo que necesita el cálculo de una semana para un grupo de personas y aplica
    /// el ajuste de marcas y el cálculo de horas.
    /// </summary>
    internal sealed class ContextoSemana
    {
        private const int DefaultLimitMinutes = 48 * 60;

        public SemanaPlanilla Semana { get; }
        public IReadOnlyDictionary<string, PersonaSemana> Personas { get; }
        private readonly HashSet<DateTime> _feriados;

        private ContextoSemana(SemanaPlanilla semana, Dictionary<string, PersonaSemana> personas, HashSet<DateTime> feriados)
        {
            Semana = semana;
            Personas = personas;
            _feriados = feriados;
        }

        public static async Task<SemanaPlanilla> SemanaAsync(IUnitOfWork uow, int year, string week, CancellationToken ct)
            => await uow.Rrhh.Catalogos.SemanasPlanilla.Query().AsNoTracking()
                   .FirstOrDefaultAsync(s => s.Year == year && s.Code == week, ct)
               ?? throw new KeyNotFoundException($"La semana {week} del año {year} no existe en el calendario de planilla.");

        public static async Task<ContextoSemana> CargarAsync(
            IUnitOfWork uow, SemanaPlanilla semana, IReadOnlyCollection<string> trabajadores, CancellationToken ct)
        {
            var asignados = await uow.Rrhh.Transacciones.HorariosSemanaTrabajador.Query().AsNoTracking()
                .Where(a => a.Year == semana.Year && a.WeekCode == semana.Code && trabajadores.Contains(a.TrabajadorCode))
                .Select(a => new { a.TrabajadorCode, a.HorarioCode })
                .ToListAsync(ct);

            var codes = asignados.Select(a => a.HorarioCode).Distinct().ToList();

            var horarios = await uow.Rrhh.Catalogos.Horarios.Query().AsNoTracking()
                .Where(h => codes.Contains(h.Code))
                .Select(h => new
                {
                    h.Code,
                    h.Name,
                    h.HasMeals,
                    h.ScheduleType,
                    Hours = h.TopeHorasOrdinarias != null ? (decimal?)h.TopeHorasOrdinarias.Hours : null
                })
                .ToDictionaryAsync(h => h.Code, ct);

            var dias = (await uow.Rrhh.Catalogos.HorariosDias.Query().AsNoTracking()
                    .Where(d => d.IsActive && codes.Contains(d.HorarioCode))
                    .ToListAsync(ct))
                .GroupBy(d => d.HorarioCode)
                .ToDictionary(g => g.Key, g => (IReadOnlyDictionary<int, HorarioDia>)g
                    .GroupBy(d => d.WeekDay).ToDictionary(x => x.Key, x => x.First()));

            var jornadas = (await uow.Rrhh.Maestros.TrabajadorJornadas.Query().AsNoTracking()
                    .Where(j => j.IsActive && trabajadores.Contains(j.TrabajadorCode))
                    .Select(j => new { j.TrabajadorCode, j.HorasExtras, j.HorasExt40 })
                    .ToListAsync(ct))
                .GroupBy(j => j.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g.Last());

            var subAreas = await HorariosSemanaRules.SubAreasAsync(uow, trabajadores, ct);

            var al40 = (await uow.Rrhh.Catalogos.SubAreasHorasAl40.Query().AsNoTracking()
                    .Where(x => x.IsActive)
                    .Select(x => new { x.SubAreaCode, x.StartTime, x.EndTime })
                    .ToListAsync(ct))
                .GroupBy(x => x.SubAreaCode)
                .ToDictionary(g => g.Key, g => g.First());

            var feriados = (await uow.Rrhh.Catalogos.Feriados.Query().AsNoTracking()
                    .Where(f => f.IsActive && f.Date >= semana.StartDate && f.Date <= semana.EndDate)
                    .Select(f => f.Date)
                    .ToListAsync(ct))
                .Select(f => f.Date)
                .ToHashSet();

            var personas = new Dictionary<string, PersonaSemana>();
            foreach (var a in asignados)
            {
                if (!horarios.TryGetValue(a.HorarioCode, out var h) || !dias.TryGetValue(a.HorarioCode, out var d)) continue;

                jornadas.TryGetValue(a.TrabajadorCode, out var jornada);

                // Inicio de la franja al 40 %: horarios de 8 horas usan la hora inicial de la subárea y
                // los de 48 horas la hora final (legacy: TPlantasHroExt40).
                int? inicio40 = null;
                if (subAreas.TryGetValue(a.TrabajadorCode, out var sub) && sub is not null && al40.TryGetValue(sub, out var f))
                {
                    var text = h.ScheduleType == "001" ? f.StartTime : h.ScheduleType == "002" ? f.EndTime : null;
                    inicio40 = Horas.Minutos(Horas.Parse(text));
                }

                personas[a.TrabajadorCode] = new PersonaSemana(
                    h.Code,
                    h.Name,
                    h.HasMeals,
                    h.Hours is { } hours ? (int)Math.Round(hours * 60m) : DefaultLimitMinutes,
                    d,
                    new ReglasPersonalCalculo(
                        jornada?.HorasExtras ?? false,
                        (jornada?.HorasExt40 ?? false) && inicio40 is not null,
                        inicio40));
            }

            return new ContextoSemana(semana, personas, feriados);
        }

        public bool EsFeriado(DateTime date) => _feriados.Contains(date.Date);

        public IEnumerable<DateTime> Fechas()
        {
            for (var d = Semana.StartDate.Date; d <= Semana.EndDate.Date; d = d.AddDays(1)) yield return d;
        }

        public static int DiaSemana(DateTime date) => (int)date.DayOfWeek + 1;

        public static HorarioDia? Programado(PersonaSemana persona, DateTime date)
            => persona.Dias.TryGetValue(DiaSemana(date), out var d) ? d : null;

        /// <summary>Calcula la entrada y salida ajustadas del día y las guarda en la entidad.</summary>
        public void Ajustar(PersonaSemana persona, AsistenciaDia dia)
        {
            var h = Programado(persona, dia.Date);
            var programado = h is null ? null : new ProgramadoDia(
                h.IsRestDay,
                Horas.Parse(h.EntryTime), Horas.Parse(h.ExitTime),
                Horas.Parse(h.LunchStart), Horas.Parse(h.LunchEnd),
                Horas.Parse(h.DinnerStart), Horas.Parse(h.DinnerEnd));

            var result = AjusteMarcasCalculator.Ajustar(programado, persona.HasMeals, new MarcasDia(
                dia.EntryMark,
                dia.ExitMark,
                dia.EarlyEntryAuthorized,
                TimeSpan.FromMinutes(dia.LateToleranceMinutes),
                TimeSpan.FromMinutes(dia.OvertimeDiscountMinutes),
                dia.DiscountLunch,
                dia.DiscountDinner,
                dia.ForceScheduledExit,
                EsFeriado(dia.Date)));

            dia.AdjustedEntry = result.Entry;
            dia.AdjustedExit = result.Exit;
        }

        /// <summary>Totales de la semana a partir de los días ya ajustados.</summary>
        public ResultadoHorasSemana Calcular(PersonaSemana persona, IEnumerable<AsistenciaDia> dias)
        {
            var horario = new HorarioCalculo(
                persona.HasMeals,
                persona.WeeklyLimitMinutes,
                persona.Dias.Values.Select(d => new JornadaDia(
                    d.WeekDay,
                    d.IsRestDay,
                    Horas.Minutos(Horas.Parse(d.EntryTime)), Horas.Minutos(Horas.Parse(d.ExitTime)),
                    Horas.Minutos(Horas.Parse(d.LunchStart)), Horas.Minutos(Horas.Parse(d.LunchEnd)),
                    Horas.Minutos(Horas.Parse(d.DinnerStart)), Horas.Minutos(Horas.Parse(d.DinnerEnd)))).ToList());

            var asistencia = dias.OrderBy(d => d.Date).Select(d => new DiaAsistenciaCalculo(
                DateOnly.FromDateTime(d.Date),
                Horas.Minutos(d.AdjustedEntry),
                Horas.Minutos(d.AdjustedExit),
                d.IsRestPermission,
                EsFeriado(d.Date),
                d.IsCompensated)).ToList();

            return HorasSemanaCalculator.Calcular(horario, asistencia, persona.Reglas);
        }

        public static void Aplicar(HorasSemanaTrabajador destino, ResultadoHorasSemana r)
        {
            static decimal H(int minutes) => Math.Round(minutes / 60m, 2, MidpointRounding.AwayFromZero);

            destino.OrdinaryHours = H(r.OrdinaryMinutes);
            destino.Overtime25Hours = H(r.Overtime25Minutes);
            destino.Overtime35Hours = H(r.Overtime35Minutes);
            destino.Overtime40Hours = H(r.Overtime40Minutes);
            destino.RestHolidayHours = H(r.RestHolidayMinutes);
            destino.CompensatedHours = H(r.CompensatedMinutes);
            destino.DaysWorked = r.DaysWorked;
            destino.Dominical = r.Dominical;
        }
    }
}
