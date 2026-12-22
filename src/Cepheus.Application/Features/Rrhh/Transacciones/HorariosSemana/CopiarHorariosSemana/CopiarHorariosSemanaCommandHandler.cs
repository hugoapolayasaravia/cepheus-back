using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.Common;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.CopiarHorariosSemana
{
    public class CopiarHorariosSemanaCommandHandler
        : IRequestHandler<CopiarHorariosSemanaCommand, CopiarHorariosSemanaResult>
    {
        private readonly IUnitOfWork _uow;

        public CopiarHorariosSemanaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CopiarHorariosSemanaResult> Handle(
            CopiarHorariosSemanaCommand request, CancellationToken cancellationToken)
        {
            var fromWeek = request.FromWeekCode.Trim();
            var toWeek = request.ToWeekCode.Trim();
            var semanas = _uow.Rrhh.Catalogos.SemanasPlanilla.Query().AsNoTracking();

            var origen = await semanas.FirstOrDefaultAsync(s => s.Year == request.FromYear && s.Code == fromWeek, cancellationToken)
                ?? throw new KeyNotFoundException($"La semana {fromWeek} del año {request.FromYear} no existe en el calendario.");
            var destino = await semanas.FirstOrDefaultAsync(s => s.Year == request.ToYear && s.Code == toWeek, cancellationToken)
                ?? throw new KeyNotFoundException($"La semana {toWeek} del año {request.ToYear} no existe en el calendario.");

            var repo = _uow.Rrhh.Transacciones.HorariosSemanaTrabajador;
            var fuente = await repo.Query().AsNoTracking()
                .Where(a => a.Year == request.FromYear && a.WeekCode == fromWeek)
                .Select(a => new { a.TrabajadorCode, a.HorarioCode })
                .ToListAsync(cancellationToken);

            // Personal vigente en la semana de destino (con filtros opcionales).
            var desde = destino.StartDate;
            var hasta = destino.EndDate;
            var todas = _uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking().Where(l => l.IsActive);
            var vigentes = todas.Where(l =>
                (l.FechaCese == null || l.FechaCese >= desde)
                && (l.FechaIngreso == null || l.FechaIngreso <= hasta)
                && !todas.Any(o => o.TrabajadorCode == l.TrabajadorCode && o.Id > l.Id));
            if (!string.IsNullOrWhiteSpace(request.TipoTrabajadorCode))
            {
                var tipo = request.TipoTrabajadorCode.Trim().ToUpper();
                vigentes = vigentes.Where(l => l.TipoTrabajadorCode == tipo);
            }
            if (!string.IsNullOrWhiteSpace(request.SubAreaCode))
            {
                var sub = request.SubAreaCode.Trim().ToUpper();
                vigentes = vigentes.Where(l => l.SubAreaCode == sub);
            }
            var codigos = fuente.Select(f => f.TrabajadorCode).ToList();
            var vigentesMap = (await vigentes.Where(l => codigos.Contains(l.TrabajadorCode))
                .Select(l => new { l.TrabajadorCode, l.SubAreaCode }).ToListAsync(cancellationToken))
                .GroupBy(l => l.TrabajadorCode).ToDictionary(g => g.Key, g => g.First().SubAreaCode);

            var permitidos = await HorariosSemanaRules.PermitidosAsync(
                _uow, vigentesMap.Values.Where(v => v != null).Select(v => v!).Distinct().ToList(), cancellationToken);

            var existentes = (await repo.Query()
                .Where(a => a.Year == request.ToYear && a.WeekCode == toWeek)
                .ToListAsync(cancellationToken))
                .ToDictionary(a => a.TrabajadorCode);

            int copiados = 0, yaAsignados = 0, noPermitidos = 0, sinPersonal = 0;
            foreach (var f in fuente)
            {
                if (!vigentesMap.TryGetValue(f.TrabajadorCode, out var sub)) { sinPersonal++; continue; }
                if (!HorariosSemanaRules.EstaPermitido(sub, f.HorarioCode, permitidos)) { noPermitidos++; continue; }

                if (existentes.TryGetValue(f.TrabajadorCode, out var actual))
                {
                    if (!request.Sobrescribir) { yaAsignados++; continue; }
                    if (actual.HorarioCode != f.HorarioCode) actual.HorarioCode = f.HorarioCode;
                    copiados++;
                    continue;
                }

                await repo.AddAsync(new HorarioSemanaTrabajador
                {
                    Year = request.ToYear,
                    WeekCode = toWeek,
                    TrabajadorCode = f.TrabajadorCode,
                    HorarioCode = f.HorarioCode
                }, cancellationToken);
                copiados++;
            }

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "Otro usuario modificó estos horarios mientras se copiaban. Vuelva a buscar e intente nuevamente.");
            }

            return new CopiarHorariosSemanaResult(copiados, yaAsignados, noPermitidos, sinPersonal);
        }
    }
}
