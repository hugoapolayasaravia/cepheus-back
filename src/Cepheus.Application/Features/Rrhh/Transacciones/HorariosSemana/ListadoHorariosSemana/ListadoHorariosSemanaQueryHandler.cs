using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.ListadoHorariosSemana
{
    public class ListadoHorariosSemanaQueryHandler
        : IRequestHandler<ListadoHorariosSemanaQuery, ListadoHorariosSemanaResult>
    {
        private const int MaxFilas = 1000;
        private readonly IUnitOfWork _uow;

        public ListadoHorariosSemanaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ListadoHorariosSemanaResult> Handle(
            ListadoHorariosSemanaQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();

            var semana = await _uow.Rrhh.Catalogos.SemanasPlanilla.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Year == year && s.Code == week, cancellationToken);

            if (semana is null)
            {
                throw new KeyNotFoundException($"La semana {week} del año {year} no existe en el calendario de planilla.");
            }

            var desde = semana.StartDate;
            var hasta = semana.EndDate;

            // Personal vigente en la semana, con su último dato laboral activo.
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

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var s = request.Search.Trim().ToLower();
                vigentes = vigentes.Where(l =>
                    l.TrabajadorCode.ToLower().Contains(s) ||
                    (l.Trabajador.PaternalSurname != null && l.Trabajador.PaternalSurname.ToLower().Contains(s)) ||
                    (l.Trabajador.MaternalSurname != null && l.Trabajador.MaternalSurname.ToLower().Contains(s)) ||
                    (l.Trabajador.FirstNames != null && l.Trabajador.FirstNames.ToLower().Contains(s)));
            }

            var asignaciones = _uow.Rrhh.Transacciones.HorariosSemanaTrabajador.Query()
                .AsNoTracking()
                .Where(a => a.Year == year && a.WeekCode == week);

            var consulta =
                from l in vigentes
                join a in asignaciones on l.TrabajadorCode equals a.TrabajadorCode into ga
                from a in ga.DefaultIfEmpty()
                select new
                {
                    l.TrabajadorCode,
                    l.Trabajador.PaternalSurname,
                    l.Trabajador.MaternalSurname,
                    l.Trabajador.FirstNames,
                    l.TipoTrabajadorCode,
                    TipoTrabajadorName = l.TipoTrabajador != null ? l.TipoTrabajador.Name : null,
                    l.SubAreaCode,
                    SubAreaName = l.SubArea != null ? l.SubArea.Name : null,
                    CargoName = l.Cargo != null ? l.Cargo.Name : null,
                    HorarioCode = a != null ? a.HorarioCode : null,
                    HorarioName = a != null ? a.Horario.Name : null
                };

            if (request.SoloSinHorario == true)
            {
                consulta = consulta.Where(x => x.HorarioCode == null);
            }

            var total = await consulta.CountAsync(cancellationToken);
            var asignados = await consulta.CountAsync(x => x.HorarioCode != null, cancellationToken);

            var filas = await consulta
                .OrderBy(x => x.PaternalSurname).ThenBy(x => x.MaternalSurname).ThenBy(x => x.FirstNames)
                .Take(MaxFilas)
                .ToListAsync(cancellationToken);

            return new ListadoHorariosSemanaResult
            {
                Year = year,
                WeekCode = week,
                StartDate = desde,
                EndDate = hasta,
                Total = total,
                Asignados = asignados,
                Truncado = total > MaxFilas,
                Items = filas.Select(x => new HorarioSemanaFila
                {
                    TrabajadorCode = x.TrabajadorCode,
                    TrabajadorName = string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                        .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                    TipoTrabajadorCode = x.TipoTrabajadorCode,
                    TipoTrabajadorName = x.TipoTrabajadorName,
                    SubAreaCode = x.SubAreaCode,
                    SubAreaName = x.SubAreaName,
                    CargoName = x.CargoName,
                    HorarioCode = x.HorarioCode,
                    HorarioName = x.HorarioName
                }).ToList()
            };
        }
    }
}
