namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Calculo
{
    /// <summary>Horario programado del día. Las horas son horas del día (00:00 - 23:59).</summary>
    public sealed record ProgramadoDia(
        bool IsRestDay,
        TimeSpan? Entry,
        TimeSpan? Exit,
        TimeSpan? LunchStart,
        TimeSpan? LunchEnd,
        TimeSpan? DinnerStart,
        TimeSpan? DinnerEnd);

    /// <summary>Marcas y autorizaciones de un día, tal como se registraron.</summary>
    public sealed record MarcasDia(
        TimeSpan? Entry,
        TimeSpan? Exit,
        TimeSpan? EarlyEntryAuthorized,  // legacy: tolerancia_ae_tdt (hora desde la que se reconoce el ingreso)
        TimeSpan? LateTolerance,         // legacy: tolerancia_de_tdt (minutos de gracia)
        TimeSpan? OvertimeDiscount,      // legacy: dcto_he_tdt (tiempo que se descuenta a la salida)
        bool DiscountLunch,              // legacy: refrigerio_tdt = 1
        bool DiscountDinner,             // legacy: cena_tdt = 1
        bool ForceScheduledExit,         // legacy: flg_dcto_hor_extra = 1 (sin horas extras)
        bool IsHoliday);

    public sealed record MarcasAjustadas(TimeSpan? Entry, TimeSpan? Exit);

    /// <summary>
    /// Convierte las marcas del reloj en la entrada y salida que se pagan.
    /// Reproduce las funciones del legacy pl_fn_entrada_firth y pl_fn_salida. Es una función pura.
    /// </summary>
    public static class AjusteMarcasCalculator
    {
        private static readonly TimeSpan Day = TimeSpan.FromDays(1);

        /// <summary>Si la salida queda hasta 5 minutos después de la programada, se toma la programada.</summary>
        private static readonly TimeSpan ExitGrace = TimeSpan.FromMinutes(5);

        public static MarcasAjustadas Ajustar(ProgramadoDia? programado, bool mealsInSchedule, MarcasDia marcas)
            => new(AjustarEntrada(programado, marcas), AjustarSalida(programado, mealsInSchedule, marcas));

        public static TimeSpan? AjustarEntrada(ProgramadoDia? programado, MarcasDia m)
        {
            if (m.Entry is not { } entry) return null;

            // Ingreso anticipado autorizado: manda sobre el horario.
            if (m.EarlyEntryAuthorized is { } authorized)
            {
                if (entry <= authorized) return authorized;
                if (!m.IsHoliday && m.LateTolerance is { } extra && authorized + extra >= entry) return authorized;
                return entry;
            }

            // En feriado no se ajusta contra el horario.
            if (m.IsHoliday || programado?.Entry is not { } scheduled) return entry;

            if (entry <= scheduled) return scheduled;
            if (m.LateTolerance is { } tolerance && scheduled + tolerance >= entry) return scheduled;
            return entry;
        }

        public static TimeSpan? AjustarSalida(ProgramadoDia? programado, bool mealsInSchedule, MarcasDia m)
        {
            var exit = DiscountOvertime(m);

            if (!m.IsHoliday && exit is { } e && programado is not null)
            {
                var lunch = m.DiscountLunch ? Duration(programado.LunchStart, programado.LunchEnd) : TimeSpan.Zero;
                var dinner = m.DiscountDinner ? Duration(programado.DinnerStart, programado.DinnerEnd) : TimeSpan.Zero;
                exit = e - MealDiscount(programado, m.Entry, m.Exit, lunch, dinner);
            }

            if (programado is { IsRestDay: false, Entry: not null, Exit: not null })
            {
                var lunch = Duration(programado.LunchStart, programado.LunchEnd);
                var dinner = Duration(programado.DinnerStart, programado.DinnerEnd);
                var scheduledExit = programado.Exit.Value;
                if (mealsInSchedule)
                    scheduledExit = Wrap(scheduledExit - MealDiscount(programado, programado.Entry, programado.Exit, lunch, dinner));

                if (m.ForceScheduledExit && m.Exit is not null) exit = scheduledExit;
                if (exit is { } x && x >= scheduledExit && x <= scheduledExit + ExitGrace) exit = scheduledExit;
            }

            return exit is { } result ? Wrap(result) : null;
        }

        /// <summary>Salida menos el descuento de horas extras registrado para el día.</summary>
        private static TimeSpan? DiscountOvertime(MarcasDia m)
        {
            if (m.Exit is not { } exit) return null;
            if (m.OvertimeDiscount is not { } discount || discount <= TimeSpan.Zero) return exit;

            var worked = m.Entry is { } entry ? Wrap(exit - entry) : TimeSpan.Zero;
            if (worked == TimeSpan.Zero || discount >= worked) return null;
            return m.Entry!.Value + worked - discount;
        }

        /// <summary>
        /// Tiempo de comidas que corresponde descontar a una jornada que va de <paramref name="entry"/> a
        /// <paramref name="exit"/>. Las condiciones son las del legacy, sin simplificar, para dar el mismo resultado.
        /// </summary>
        private static TimeSpan MealDiscount(
            ProgramadoDia p, TimeSpan? entry, TimeSpan? exit, TimeSpan lunch, TimeSpan dinner)
        {
            var hasLunch = p.LunchStart is not null && p.LunchEnd is not null;
            var hasDinner = p.DinnerStart is not null && p.DinnerEnd is not null;

            if (entry is not { } e || exit is not { } s) return TimeSpan.Zero;

            if (!hasLunch)
                return hasDinner && SingleMeal(e, s, p.DinnerStart!.Value, p.DinnerEnd!.Value) ? dinner : TimeSpan.Zero;
            if (!hasDinner)
                return SingleMeal(e, s, p.LunchStart!.Value, p.LunchEnd!.Value) ? lunch : TimeSpan.Zero;

            var entA = p.LunchStart!.Value;
            var salA = p.LunchEnd!.Value;
            var entC = p.DinnerStart!.Value;
            var salC = p.DinnerEnd!.Value;

            if ((e < entA && Between(s, salA, salC)) || (e > entC && s < salC && s < e))
                return lunch;

            if ((Between(e, salA, entC) && s > salC) || (Between(e, entA, entC) && s < salA && s < e))
                return dinner;

            if ((e < entA && s > salC)
                || (e < entA && s < entA && s < e)
                || (Between(e, salA, entC) && Between(s, salA, entC) && s < e)
                || (e > entC && s > entC && s < e)
                || (entC < salC && salA < entC && entA < salA && e < entA && s < e))
                return lunch + dinner;

            return TimeSpan.Zero;
        }

        /// <summary>Indica si la única comida del día cae dentro de la jornada.</summary>
        private static bool SingleMeal(TimeSpan e, TimeSpan s, TimeSpan from, TimeSpan to)
            => (s > e && to > from && Between(to, e, s) && Between(from, e, s))
               || (e < from && s < e && from < s)
               || (e < from && from < to && s < e)
               || (s < e && to < s && from < to)
               // La comida empieza justo al ingresar en un turno que pasa la medianoche (ej. cena 18:00 en
               // el turno de 18:00 a 02:45). El legacy la descuenta porque guarda la otra comida como 00:00.
               || (e == from && from < to && s < e);

        private static bool Between(TimeSpan value, TimeSpan from, TimeSpan to) => value >= from && value <= to;

        private static TimeSpan Duration(TimeSpan? from, TimeSpan? to)
            => from is { } f && to is { } t ? Wrap(t - f) : TimeSpan.Zero;

        private static TimeSpan Wrap(TimeSpan value)
        {
            var ticks = value.Ticks % Day.Ticks;
            return TimeSpan.FromTicks(ticks < 0 ? ticks + Day.Ticks : ticks);
        }
    }
}
