using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.SaveTareoTrabajador
{
    public class SaveTareoTrabajadorCommandHandler : IRequestHandler<SaveTareoTrabajadorCommand, Unit>
    {
        private const string Conflicto =
            "Otro usuario modificó este tareo mientras trabajaba. Vuelva a abrirlo e intente nuevamente.";

        private readonly IUnitOfWork _uow;

        public SaveTareoTrabajadorCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(SaveTareoTrabajadorCommand request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = request.WeekCode.Trim();
            var code = request.TrabajadorCode.Trim().ToUpper();

            var semana = await ContextoSemana.SemanaAsync(_uow, year, week, cancellationToken);
            var contexto = await ContextoSemana.CargarAsync(_uow, semana, new[] { code }, cancellationToken);
            if (!contexto.Personas.TryGetValue(code, out var persona))
            {
                throw new KeyNotFoundException(
                    $"El trabajador {code} no tiene horario asignado (o el horario no tiene días) en la semana {week} de {year}.");
            }

            var repo = _uow.Rrhh.Transacciones.AsistenciaDias;
            var existentes = (await repo.Query()
                    .Where(d => d.TrabajadorCode == code && d.Date >= semana.StartDate && d.Date <= semana.EndDate)
                    .ToListAsync(cancellationToken))
                .ToDictionary(d => d.Date.Date);

            var fechas = contexto.Fechas().ToHashSet();

            // Si una fecha llega repetida vale la última.
            foreach (var item in request.Dias.GroupBy(d => d.Date.Date).Select(g => g.Last()))
            {
                var fecha = item.Date.Date;
                if (!fechas.Contains(fecha))
                {
                    throw new InvalidOperationException($"La fecha {fecha:dd/MM/yyyy} no pertenece a la semana {week} de {year}.");
                }

                if (existentes.TryGetValue(fecha, out var dia))
                {
                    if (item.RowVersion != Convert.ToBase64String(dia.RowVersion)) throw new InvalidOperationException(Conflicto);
                }
                else
                {
                    dia = new AsistenciaDia { Year = year, WeekCode = week, TrabajadorCode = code, Date = fecha };
                    await repo.AddAsync(dia, cancellationToken);
                    existentes[fecha] = dia;
                }

                dia.EntryMark = Horas.Parse(item.EntryMark);
                dia.ExitMark = Horas.Parse(item.ExitMark);
                dia.EarlyEntryAuthorized = Horas.Parse(item.EarlyEntryAuthorized);
                dia.LateToleranceMinutes = item.LateToleranceMinutes;
                dia.OvertimeDiscountMinutes = item.OvertimeDiscountMinutes;
                dia.DiscountLunch = item.DiscountLunch;
                dia.DiscountDinner = item.DiscountDinner;
                dia.ForceScheduledExit = item.ForceScheduledExit;
                dia.IsRestPermission = item.IsRestPermission;
                dia.IsCompensated = item.IsCompensated;
                dia.MotivoDiaCode = string.IsNullOrWhiteSpace(item.MotivoDiaCode) ? null : item.MotivoDiaCode.Trim();
            }

            foreach (var dia in existentes.Values) contexto.Ajustar(persona, dia);

            var horasRepo = _uow.Rrhh.Transacciones.HorasSemanaTrabajador;
            var horas = await horasRepo.Query()
                .FirstOrDefaultAsync(x => x.Year == year && x.WeekCode == week && x.TrabajadorCode == code, cancellationToken);
            if (horas is null)
            {
                horas = new HorasSemanaTrabajador { Year = year, WeekCode = week, TrabajadorCode = code };
                await horasRepo.AddAsync(horas, cancellationToken);
            }
            ContextoSemana.Aplicar(horas, contexto.Calcular(persona, existentes.Values));

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(Conflicto);
            }

            return Unit.Value;
        }
    }
}
