using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.GetTareoTrabajador
{
    public class GetTareoTrabajadorQueryHandler : IRequestHandler<GetTareoTrabajadorQuery, TareoTrabajadorDto>
    {
        private readonly IUnitOfWork _uow;

        public GetTareoTrabajadorQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TareoTrabajadorDto> Handle(GetTareoTrabajadorQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = request.WeekCode.Trim();
            var code = request.TrabajadorCode.Trim().ToUpper();

            var semana = await ContextoSemana.SemanaAsync(_uow, year, week, cancellationToken);

            var t = await _uow.Rrhh.Maestros.Trabajadores.Query().AsNoTracking()
                        .Where(x => x.Code == code)
                        .Select(x => new { x.PaternalSurname, x.MaternalSurname, x.FirstNames })
                        .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new KeyNotFoundException($"El trabajador {code} no existe.");

            var contexto = await ContextoSemana.CargarAsync(_uow, semana, new[] { code }, cancellationToken);
            if (!contexto.Personas.TryGetValue(code, out var persona))
            {
                throw new KeyNotFoundException(
                    $"El trabajador {code} no tiene horario asignado (o el horario no tiene días) en la semana {week} de {year}.");
            }

            var registrados = (await _uow.Rrhh.Transacciones.AsistenciaDias.Query().AsNoTracking()
                    .Where(d => d.TrabajadorCode == code && d.Date >= semana.StartDate && d.Date <= semana.EndDate)
                    .ToListAsync(cancellationToken))
                .ToDictionary(d => d.Date.Date);

            var dto = new TareoTrabajadorDto
            {
                Year = year,
                WeekCode = week,
                TrabajadorCode = code,
                TrabajadorName = string.Join(' ', new[] { t.PaternalSurname, t.MaternalSurname, t.FirstNames }
                    .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                HorarioCode = persona.HorarioCode,
                HorarioName = persona.HorarioName,
                HorasExtras = persona.Reglas.OvertimeEnabled,
                Al40 = persona.Reglas.Apply40Rule
            };

            foreach (var fecha in contexto.Fechas())
            {
                var h = ContextoSemana.Programado(persona, fecha);
                var descanso = h?.IsRestDay ?? false;
                registrados.TryGetValue(fecha, out var d);

                dto.Dias.Add(new TareoDiaDto
                {
                    Date = fecha,
                    WeekDay = ContextoSemana.DiaSemana(fecha),
                    IsHoliday = contexto.EsFeriado(fecha),
                    IsScheduledRest = descanso,
                    ScheduledEntry = h?.EntryTime,
                    ScheduledExit = h?.ExitTime,
                    Registrado = d is not null,
                    EntryMark = Horas.Texto(d?.EntryMark),
                    ExitMark = Horas.Texto(d?.ExitMark),
                    EarlyEntryAuthorized = Horas.Texto(d?.EarlyEntryAuthorized),
                    LateToleranceMinutes = d?.LateToleranceMinutes ?? h?.ToleranceMinutes ?? 0,
                    OvertimeDiscountMinutes = d?.OvertimeDiscountMinutes ?? 0,
                    DiscountLunch = d?.DiscountLunch ?? true,
                    DiscountDinner = d?.DiscountDinner ?? true,
                    ForceScheduledExit = d?.ForceScheduledExit ?? false,
                    IsRestPermission = d?.IsRestPermission ?? descanso,
                    IsCompensated = d?.IsCompensated ?? false,
                    MotivoDiaCode = d?.MotivoDiaCode,
                    AdjustedEntry = Horas.Texto(d?.AdjustedEntry),
                    AdjustedExit = Horas.Texto(d?.AdjustedExit),
                    RowVersion = d is null ? null : Convert.ToBase64String(d.RowVersion)
                });
            }

            var totales = await _uow.Rrhh.Transacciones.HorasSemanaTrabajador.Query().AsNoTracking()
                .FirstOrDefaultAsync(x => x.Year == year && x.WeekCode == week && x.TrabajadorCode == code, cancellationToken);
            if (totales is not null)
            {
                dto.Totales = new TareoTotalesDto
                {
                    OrdinaryHours = totales.OrdinaryHours,
                    Overtime25Hours = totales.Overtime25Hours,
                    Overtime35Hours = totales.Overtime35Hours,
                    Overtime40Hours = totales.Overtime40Hours,
                    RestHolidayHours = totales.RestHolidayHours,
                    CompensatedHours = totales.CompensatedHours,
                    DaysWorked = totales.DaysWorked,
                    Dominical = totales.Dominical
                };
            }

            return dto;
        }
    }
}
