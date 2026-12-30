using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.ListadoTareo
{
    public class ListadoTareoQueryHandler : IRequestHandler<ListadoTareoQuery, PagedResult<TareoFila>>
    {
        private readonly IUnitOfWork _uow;

        public ListadoTareoQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<TareoFila>> Handle(ListadoTareoQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var semana = await ContextoSemana.SemanaAsync(_uow, year, week, cancellationToken);
            var desde = semana.StartDate;
            var hasta = semana.EndDate;

            var page = Math.Max(1, request.PageNumber ?? 1);
            var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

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

            if (!string.IsNullOrWhiteSpace(request.TrabajadorCode))
            {
                var code = request.TrabajadorCode.Trim().ToUpper();
                vigentes = vigentes.Where(l => l.TrabajadorCode == code);
            }

            var asignaciones = _uow.Rrhh.Transacciones.HorariosSemanaTrabajador.Query().AsNoTracking()
                .Where(a => a.Year == year && a.WeekCode == week);
            var horas = _uow.Rrhh.Transacciones.HorasSemanaTrabajador.Query().AsNoTracking()
                .Where(h => h.Year == year && h.WeekCode == week);

            var consulta =
                from l in vigentes
                join a in asignaciones on l.TrabajadorCode equals a.TrabajadorCode into ga
                from a in ga.DefaultIfEmpty()
                join h in horas on l.TrabajadorCode equals h.TrabajadorCode into gh
                from h in gh.DefaultIfEmpty()
                select new
                {
                    l.TrabajadorCode,
                    l.Trabajador.PaternalSurname,
                    l.Trabajador.MaternalSurname,
                    l.Trabajador.FirstNames,
                    SubAreaName = l.SubArea != null ? l.SubArea.Name : null,
                    HorarioCode = a != null ? a.HorarioCode : null,
                    HorarioName = a != null ? a.Horario.Name : null,
                    Calculado = h != null,
                    DaysWorked = h != null ? (int?)h.DaysWorked : null,
                    Ordinary = h != null ? (decimal?)h.OrdinaryHours : null,
                    E25 = h != null ? (decimal?)h.Overtime25Hours : null,
                    E35 = h != null ? (decimal?)h.Overtime35Hours : null,
                    E40 = h != null ? (decimal?)h.Overtime40Hours : null,
                    Rest = h != null ? (decimal?)h.RestHolidayHours : null
                };

            var total = await consulta.CountAsync(cancellationToken);
            var desc = request.SortDescending == true;

            consulta = request.SortBy?.ToLower() switch
            {
                "nombre" => desc
                    ? consulta.OrderByDescending(x => x.PaternalSurname).ThenByDescending(x => x.MaternalSurname).ThenByDescending(x => x.FirstNames)
                    : consulta.OrderBy(x => x.PaternalSurname).ThenBy(x => x.MaternalSurname).ThenBy(x => x.FirstNames),
                "horario" => desc
                    ? consulta.OrderByDescending(x => x.HorarioCode).ThenBy(x => x.TrabajadorCode)
                    : consulta.OrderBy(x => x.HorarioCode).ThenBy(x => x.TrabajadorCode),
                _ => desc
                    ? consulta.OrderByDescending(x => x.TrabajadorCode)
                    : consulta.OrderBy(x => x.TrabajadorCode)
            };

            var filas = await consulta.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);

            var items = filas.Select(x => new TareoFila
            {
                TrabajadorCode = x.TrabajadorCode,
                TrabajadorName = string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                    .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                SubAreaName = x.SubAreaName,
                HorarioCode = x.HorarioCode,
                HorarioName = x.HorarioName,
                Calculado = x.Calculado,
                DaysWorked = x.DaysWorked,
                OrdinaryHours = x.Ordinary,
                Overtime25Hours = x.E25,
                Overtime35Hours = x.E35,
                Overtime40Hours = x.E40,
                RestHolidayHours = x.Rest
            }).ToList();

            return PagedResult<TareoFila>.Create(items, total, page, size);
        }
    }
}
