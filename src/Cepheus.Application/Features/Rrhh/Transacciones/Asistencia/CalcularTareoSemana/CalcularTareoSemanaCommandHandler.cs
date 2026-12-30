using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.CalcularTareoSemana
{
    public class CalcularTareoSemanaCommandHandler
        : IRequestHandler<CalcularTareoSemanaCommand, CalcularTareoSemanaResult>
    {
        private readonly IUnitOfWork _uow;

        public CalcularTareoSemanaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CalcularTareoSemanaResult> Handle(
            CalcularTareoSemanaCommand request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var semana = await ContextoSemana.SemanaAsync(_uow, year, week, cancellationToken);

            var dias = await _uow.Rrhh.Transacciones.AsistenciaDias.Query()
                .Where(d => d.Date >= semana.StartDate && d.Date <= semana.EndDate)
                .ToListAsync(cancellationToken);
            var porTrabajador = dias.GroupBy(d => d.TrabajadorCode).ToDictionary(g => g.Key, g => g.ToList());

            var contexto = await ContextoSemana.CargarAsync(_uow, semana, porTrabajador.Keys.ToList(), cancellationToken);

            var horasRepo = _uow.Rrhh.Transacciones.HorasSemanaTrabajador;
            var existentes = (await horasRepo.Query()
                    .Where(x => x.Year == year && x.WeekCode == week)
                    .ToListAsync(cancellationToken))
                .ToDictionary(x => x.TrabajadorCode);

            int calculados = 0, sinHorario = 0;
            foreach (var (code, lista) in porTrabajador)
            {
                if (!contexto.Personas.TryGetValue(code, out var persona))
                {
                    sinHorario++;
                    continue;
                }

                foreach (var dia in lista) contexto.Ajustar(persona, dia);

                if (!existentes.TryGetValue(code, out var horas))
                {
                    horas = new HorasSemanaTrabajador { Year = year, WeekCode = week, TrabajadorCode = code };
                    await horasRepo.AddAsync(horas, cancellationToken);
                }
                ContextoSemana.Aplicar(horas, contexto.Calcular(persona, lista));
                calculados++;
            }

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "Otro usuario modificó el tareo mientras se calculaba. Vuelva a calcular.");
            }

            return new CalcularTareoSemanaResult(calculados, sinHorario);
        }
    }
}
