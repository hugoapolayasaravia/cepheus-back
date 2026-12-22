namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Calculo
{
    /// <summary>Un día del horario. Las horas son minutos desde la medianoche (0-1439).</summary>
    public sealed record JornadaDia(
        int WeekDay,                 // 1 = domingo ... 7 = sábado (igual que el legacy)
        bool IsRestDay,
        int? EntryMinute,
        int? ExitMinute,
        int? LunchStartMinute,
        int? LunchEndMinute,
        int? DinnerStartMinute,
        int? DinnerEndMinute);

    /// <summary>Horario de la semana de una persona.</summary>
    public sealed record HorarioCalculo(
        bool HasMeals,               // horario con refrigerio (legacy: horref_trh)
        int WeeklyLimitMinutes,      // tope de horas ordinarias de la semana (ej. 48 h = 2880)
        IReadOnlyList<JornadaDia> Days);

    /// <summary>Asistencia de un día, con la entrada y salida ya ajustadas (tolerancia y descuento aplicados).</summary>
    public sealed record DiaAsistenciaCalculo(
        DateOnly Date,
        int? AdjustedEntryMinute,
        int? AdjustedExitMinute,
        bool IsRestPermission,       // permiso de descanso (legacy: permiso_tdt = 1)
        bool IsHoliday,
        bool IsCompensated);         // horas compensadas (legacy: flg_horcom_tdt = 1)

    /// <summary>Reglas propias de la persona y de su subárea.</summary>
    public sealed record ReglasPersonalCalculo(
        bool OvertimeEnabled,        // legacy: hor_extr_tra = 'S'
        bool Apply40Rule,            // legacy: horas_ext40_tra = 1
        int? Rule40StartMinute);     // inicio de la franja al 40 % de la subárea, en minutos (ej. 06:00 = 360)

    public sealed record ResultadoHorasSemana(
        int OrdinaryMinutes,
        int Overtime25Minutes,
        int Overtime35Minutes,
        int Overtime40Minutes,
        int RestHolidayMinutes,
        int CompensatedMinutes,
        int DaysWorked,
        decimal Dominical);

    /// <summary>
    /// Cálculo de las horas de una semana (reglas del legacy pl_sp_calcula_hr_extras, validadas contra la semana 57 de 2011).
    /// Es una función pura: no usa base de datos.
    /// </summary>
    public static class HorasSemanaCalculator
    {
        private const int DayMinutes = 1440;

        /// <summary>Minutos de extras que se pagan al 25 % cada día antes de pasar al 35 %.</summary>
        public const int FirstOvertimeBlockMinutes = 120;

        public static ResultadoHorasSemana Calcular(
            HorarioCalculo horario,
            IReadOnlyList<DiaAsistenciaCalculo> dias,
            ReglasPersonalCalculo reglas)
        {
            var limit = horario.WeeklyLimitMinutes;
            var porDia = horario.Days.ToDictionary(d => d.WeekDay);
            var worked = new List<DiaTrabajado>();
            var restHoliday = 0;
            var compensated = 0;

            foreach (var dia in dias)
            {
                // Un día sin entrada o sin salida no cuenta.
                if (dia.AdjustedEntryMinute is null || dia.AdjustedExitMinute is null) continue;
                var entry = dia.AdjustedEntryMinute.Value;
                var exit = dia.AdjustedExitMinute.Value;
                var minutes = Length(entry, exit);

                // Descanso o feriado trabajado: todo el día va a su propia bolsa.
                if (dia.IsRestPermission || dia.IsHoliday)
                {
                    if (dia.IsCompensated) compensated += minutes;
                    else restHoliday += minutes;
                    continue;
                }

                var weekDay = (int)dia.Date.DayOfWeek + 1;
                porDia.TryGetValue(weekDay, out var jornada);
                var scheduled = jornada is { IsRestDay: false, EntryMinute: not null, ExitMinute: not null };

                if (scheduled)
                {
                    var (windowStart, windowLength) = Window(jornada!, horario.HasMeals);
                    var ordinary = Overlap(entry, minutes, windowStart, windowLength);
                    worked.Add(new DiaTrabajado(minutes, ordinary, false, dia.IsCompensated));
                }
                else
                {
                    worked.Add(new DiaTrabajado(minutes, 0, true, dia.IsCompensated));
                }
            }

            // Los días de descanso del horario que se trabajaron completan las ordinarias hasta el tope semanal,
            // con un máximo de tope / 6 por día.
            var scheduledOrdinary = worked.Where(d => !d.IsRest).Sum(d => d.Ordinary);
            var capacity = Math.Max(0, limit - scheduledOrdinary);
            var perRestDay = limit / 6;
            foreach (var d in worked.Where(d => d.IsRest))
            {
                var take = Math.Min(d.Minutes, Math.Min(capacity, perRestDay));
                d.Ordinary = take;
                capacity -= take;
            }

            var ordinaryTotal = Math.Min(worked.Sum(d => d.Ordinary), limit);

            int e25 = 0, e35 = 0, e40 = 0;
            var startOf40 = reglas.Apply40Rule ? reglas.Rule40StartMinute : null;

            foreach (var d in worked)
            {
                var extra = d.Minutes - d.Ordinary;
                if (extra <= 0 || !reglas.OvertimeEnabled) continue;

                if (d.IsCompensated)
                {
                    compensated += extra;
                    continue;
                }

                if (startOf40 is null)
                {
                    e25 += Math.Min(extra, FirstOvertimeBlockMinutes);
                    e35 += Math.Max(0, extra - FirstOvertimeBlockMinutes);
                }
                else if (startOf40 > FirstOvertimeBlockMinutes)
                {
                    e25 += Math.Min(extra, FirstOvertimeBlockMinutes);
                    e35 += Math.Max(0, Math.Min(extra, startOf40.Value) - FirstOvertimeBlockMinutes);
                    e40 += Math.Max(0, extra - startOf40.Value);
                }
                else
                {
                    e25 += Math.Min(extra, startOf40.Value);
                    e40 += Math.Max(0, extra - startOf40.Value);
                }
            }

            var dominical = Math.Round(ordinaryTotal / 60m / 6m, 2, MidpointRounding.AwayFromZero);

            return new ResultadoHorasSemana(
                ordinaryTotal, e25, e35, e40, restHoliday, compensated, worked.Count, dominical);
        }

        /// <summary>
        /// Ventana de la jornada del día: desde la entrada hasta la salida menos el descuento. El descuento es el
        /// almuerzo (y la cena) cuando el horario tiene refrigerio y ese intervalo cae dentro de la jornada.
        /// </summary>
        private static (int Start, int Length) Window(JornadaDia j, bool hasMeals)
        {
            var entry = j.EntryMinute!.Value;
            var exit = j.ExitMinute!.Value;
            var discount = 0;

            if (hasMeals)
            {
                if (j.LunchStartMinute is { } ls && j.LunchEndMinute is { } le && Inside(entry, exit, ls, le))
                    discount += Length(ls, le);
                if (j.DinnerStartMinute is { } ds && j.DinnerEndMinute is { } de && Inside(entry, exit, ds, de))
                    discount += Length(ds, de);
            }

            var windowEnd = Mod(exit - discount);
            return (entry, Length(entry, windowEnd));
        }

        private static bool Inside(int entry, int exit, int from, int to)
        {
            var span = Length(entry, exit);
            var relFrom = Length(entry, from);
            var relTo = Length(entry, to);
            return relFrom < relTo && relTo <= span;
        }

        private static int Mod(int value) => ((value % DayMinutes) + DayMinutes) % DayMinutes;

        /// <summary>Minutos entre dos horas del día, en círculo de 24 horas.</summary>
        private static int Length(int start, int end) => Mod(end - start);

        /// <summary>Minutos en común entre dos intervalos circulares.</summary>
        private static int Overlap(int aStart, int aLength, int bStart, int bLength)
        {
            var total = 0;
            for (var shift = -DayMinutes; shift <= DayMinutes; shift += DayMinutes)
            {
                var low = Math.Max(aStart, bStart + shift);
                var high = Math.Min(aStart + aLength, bStart + shift + bLength);
                if (high > low) total += high - low;
            }
            return total;
        }

        private sealed class DiaTrabajado
        {
            public DiaTrabajado(int minutes, int ordinary, bool isRest, bool isCompensated)
            {
                Minutes = minutes;
                Ordinary = ordinary;
                IsRest = isRest;
                IsCompensated = isCompensated;
            }

            public int Minutes { get; }
            public int Ordinary { get; set; }
            public bool IsRest { get; }
            public bool IsCompensated { get; }
        }
    }
}
