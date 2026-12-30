using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ListadoPlanilla
{
    public class ListadoPlanillaQueryHandler : IRequestHandler<ListadoPlanillaQuery, ListadoPlanillaResult>
    {
        private readonly IUnitOfWork _uow;

        public ListadoPlanillaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ListadoPlanillaResult> Handle(ListadoPlanillaQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var page = Math.Max(1, request.PageNumber ?? 1);
            var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

            var consulta = _uow.Rrhh.Transacciones.PlanillasTrabajador.Query().AsNoTracking()
                .Where(p => p.Year == year && p.WeekCode == week);

            DateTime? cerradaEl = null;
            string? cerradaPor = null;
            string? asientoContable = null;

            if (!string.IsNullOrWhiteSpace(request.TipoTrabajadorCode))
            {
                var tipo = request.TipoTrabajadorCode.Trim().ToUpper();
                consulta = consulta.Where(p => p.TipoTrabajadorCode == tipo);

                var cierre = await _uow.Rrhh.Transacciones.PlanillaCierres.Query().AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Year == year && c.WeekCode == week && c.TipoTrabajadorCode == tipo,
                        cancellationToken);
                cerradaEl = cierre?.CreatedAt;
                cerradaPor = cierre?.CreatedBy;
                asientoContable = cierre?.AsientoContable?.Trim();
            }

            else
            {
                // Sin tipo, la lista es la semanal: la semana 10 no se mezcla con el mes 10.
                var mensuales = await _uow.Rrhh.Catalogos.TiposTrabajador.Query().AsNoTracking()
                    .Where(t => t.TipoPlanillaCode == PeriodoPlanilla.TipoPlanillaMensual)
                    .Select(t => t.Code)
                    .ToListAsync(cancellationToken);
                consulta = consulta.Where(p => !mensuales.Contains(p.TipoTrabajadorCode));
            }

            if (!string.IsNullOrWhiteSpace(request.TrabajadorCode))
            {
                var code = request.TrabajadorCode.Trim().ToUpper();
                consulta = consulta.Where(p => p.TrabajadorCode == code);
            }

            var total = await consulta.CountAsync(cancellationToken);

            // Totales de todo lo filtrado, no solo de la página.
            var sumas = await consulta
                .GroupBy(p => 1)
                .Select(g => new PlanillaTotales(
                    g.Sum(p => p.TotalIngresos),
                    g.Sum(p => p.TotalDescuentos),
                    g.Sum(p => p.TotalAportes),
                    g.Sum(p => p.Neto)))
                .FirstOrDefaultAsync(cancellationToken) ?? new PlanillaTotales(0, 0, 0, 0);

            var desc = request.SortDescending == true;
            consulta = request.SortBy?.ToLower() switch
            {
                "nombre" => desc
                    ? consulta.OrderByDescending(p => p.Trabajador.PaternalSurname).ThenByDescending(p => p.Trabajador.MaternalSurname).ThenByDescending(p => p.Trabajador.FirstNames)
                    : consulta.OrderBy(p => p.Trabajador.PaternalSurname).ThenBy(p => p.Trabajador.MaternalSurname).ThenBy(p => p.Trabajador.FirstNames),
                "ingresos" => desc
                    ? consulta.OrderByDescending(p => p.TotalIngresos).ThenBy(p => p.TrabajadorCode)
                    : consulta.OrderBy(p => p.TotalIngresos).ThenBy(p => p.TrabajadorCode),
                "neto" => desc
                    ? consulta.OrderByDescending(p => p.Neto).ThenBy(p => p.TrabajadorCode)
                    : consulta.OrderBy(p => p.Neto).ThenBy(p => p.TrabajadorCode),
                _ => desc
                    ? consulta.OrderByDescending(p => p.TrabajadorCode)
                    : consulta.OrderBy(p => p.TrabajadorCode)
            };

            var filas = await consulta.Skip((page - 1) * size).Take(size)
                .Select(p => new
                {
                    p.TrabajadorCode,
                    p.Trabajador.PaternalSurname,
                    p.Trabajador.MaternalSurname,
                    p.Trabajador.FirstNames,
                    p.SueldoBasico,
                    p.TotalIngresos,
                    p.TotalDescuentos,
                    p.TotalAportes,
                    p.Neto
                })
                .ToListAsync(cancellationToken);

            var items = filas.Select(x => new PlanillaFila
            {
                TrabajadorCode = x.TrabajadorCode,
                TrabajadorName = string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                    .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                SueldoBasico = x.SueldoBasico,
                TotalIngresos = x.TotalIngresos,
                TotalDescuentos = x.TotalDescuentos,
                TotalAportes = x.TotalAportes,
                Neto = x.Neto
            }).ToList();

            return new ListadoPlanillaResult(PagedResult<PlanillaFila>.Create(items, total, page, size), sumas, cerradaEl, cerradaPor, asientoContable);
        }
    }
}
