using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.Common;
using Cepheus.Domain.Rrhh.Transacciones;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.SaveHorariosSemanaLote
{
    public class SaveHorariosSemanaLoteCommandHandler
        : IRequestHandler<SaveHorariosSemanaLoteCommand, SaveHorariosSemanaLoteResult>
    {
        private readonly IUnitOfWork _uow;

        public SaveHorariosSemanaLoteCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<SaveHorariosSemanaLoteResult> Handle(
            SaveHorariosSemanaLoteCommand request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = request.WeekCode.Trim();

            var existeSemana = await _uow.Rrhh.Catalogos.SemanasPlanilla.Query()
                .AnyAsync(s => s.Year == year && s.Code == week, cancellationToken);
            if (!existeSemana)
            {
                throw new KeyNotFoundException($"La semana {week} del año {year} no existe en el calendario de planilla.");
            }

            // Una fila por trabajador (si viene repetido, vale la última).
            var items = request.Items
                .GroupBy(i => i.TrabajadorCode.Trim().ToUpper())
                .Select(g => (Trabajador: g.Key, Horario: string.IsNullOrWhiteSpace(g.Last().HorarioCode)
                    ? null : g.Last().HorarioCode!.Trim().ToUpper()))
                .ToList();

            var trabajadores = items.Select(i => i.Trabajador).ToList();
            var horarios = items.Where(i => i.Horario != null).Select(i => i.Horario!).Distinct().ToList();

            var trabajadoresValidos = (await _uow.Rrhh.Maestros.Trabajadores.Query()
                .Where(t => trabajadores.Contains(t.Code)).Select(t => t.Code).ToListAsync(cancellationToken))
                .ToHashSet();
            var horariosValidos = (await _uow.Rrhh.Catalogos.Horarios.Query()
                .Where(h => h.IsActive && horarios.Contains(h.Code)).Select(h => h.Code).ToListAsync(cancellationToken))
                .ToHashSet();

            var subAreas = await HorariosSemanaRules.SubAreasAsync(_uow, trabajadores, cancellationToken);
            var permitidos = await HorariosSemanaRules.PermitidosAsync(
                _uow, subAreas.Values.Where(v => v != null).Select(v => v!).Distinct().ToList(), cancellationToken);

            var errores = new List<string>();
            foreach (var (trabajador, horario) in items)
            {
                if (!trabajadoresValidos.Contains(trabajador))
                {
                    errores.Add($"El trabajador {trabajador} no existe.");
                    continue;
                }
                if (horario is null) continue;
                if (!horariosValidos.Contains(horario))
                {
                    errores.Add($"Trabajador {trabajador}: el horario {horario} no existe o está inactivo.");
                    continue;
                }
                subAreas.TryGetValue(trabajador, out var sub);
                if (!HorariosSemanaRules.EstaPermitido(sub, horario, permitidos))
                {
                    errores.Add($"Trabajador {trabajador}: el horario {horario} no está permitido para su subárea {sub}.");
                }
            }

            if (errores.Count > 0)
            {
                var mostrados = errores.Take(10).ToList();
                if (errores.Count > 10) mostrados.Add($"... y {errores.Count - 10} errores más.");
                throw new ValidationException(mostrados.Select(e => new ValidationFailure("items", e)));
            }

            var repo = _uow.Rrhh.Transacciones.HorariosSemanaTrabajador;
            var existentes = (await repo.Query()
                .Where(a => a.Year == year && a.WeekCode == week && trabajadores.Contains(a.TrabajadorCode))
                .ToListAsync(cancellationToken))
                .ToDictionary(a => a.TrabajadorCode);

            int insertados = 0, actualizados = 0, eliminados = 0;
            foreach (var (trabajador, horario) in items)
            {
                existentes.TryGetValue(trabajador, out var actual);

                if (horario is null)
                {
                    if (actual is not null) { repo.Remove(actual); eliminados++; }
                    continue;
                }

                if (actual is null)
                {
                    await repo.AddAsync(new HorarioSemanaTrabajador
                    {
                        Year = year,
                        WeekCode = week,
                        TrabajadorCode = trabajador,
                        HorarioCode = horario
                    }, cancellationToken);
                    insertados++;
                }
                else if (actual.HorarioCode != horario)
                {
                    actual.HorarioCode = horario;
                    actualizados++;
                }
            }

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "Otro usuario modificó estos horarios mientras trabajaba. Vuelva a buscar e intente nuevamente.");
            }

            return new SaveHorariosSemanaLoteResult(insertados, actualizados, eliminados);
        }
    }
}
