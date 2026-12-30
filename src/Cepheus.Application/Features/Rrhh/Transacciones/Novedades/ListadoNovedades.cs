using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Novedades
{
    public class ListadoNovedadesQuery : IRequest<PagedResult<NovedadFila>>
    {
        public int Year { get; set; }
        public string WeekCode { get; set; } = default!;
        public string? TipoTrabajadorCode { get; set; }
        public string? TrabajadorCode { get; set; }
        public string? Code { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SortBy { get; set; }      // trabajador | nombre | codigo | importe
        public bool? SortDescending { get; set; }
    }

    public class NovedadFila
    {
        public int Id { get; set; }
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public string Code { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Amount { get; set; }
        public byte[] RowVersion { get; set; } = default!;
    }

    public class ListadoNovedadesQueryHandler : IRequestHandler<ListadoNovedadesQuery, PagedResult<NovedadFila>>
    {
        private readonly IUnitOfWork _uow;

        public ListadoNovedadesQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<NovedadFila>> Handle(ListadoNovedadesQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var page = Math.Max(1, request.PageNumber ?? 1);
            var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

            var novedades = _uow.Rrhh.Transacciones.PlanillaNovedades.Query().AsNoTracking()
                .Where(n => n.Year == year && n.WeekCode == week);

            var activos = _uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking().Where(l => l.IsActive);
            if (!string.IsNullOrWhiteSpace(request.TipoTrabajadorCode))
            {
                var tipo = request.TipoTrabajadorCode.Trim().ToUpper();
                var delTipo = activos.Where(l => l.TipoTrabajadorCode == tipo).Select(l => l.TrabajadorCode);
                novedades = novedades.Where(n => delTipo.Contains(n.TrabajadorCode));
            }
            else
            {
                // Sin tipo, la lista es la semanal: no muestra al personal que se paga por mes.
                var mensuales = await _uow.Rrhh.Catalogos.TiposTrabajador.Query().AsNoTracking()
                    .Where(t => t.TipoPlanillaCode == PeriodoPlanilla.TipoPlanillaMensual)
                    .Select(t => t.Code)
                    .ToListAsync(cancellationToken);
                var porMes = activos.Where(l => mensuales.Contains(l.TipoTrabajadorCode!)).Select(l => l.TrabajadorCode);
                novedades = novedades.Where(n => !porMes.Contains(n.TrabajadorCode));
            }

            if (!string.IsNullOrWhiteSpace(request.TrabajadorCode))
            {
                var trabajador = request.TrabajadorCode.Trim().ToUpper();
                novedades = novedades.Where(n => n.TrabajadorCode == trabajador);
            }

            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                var code = request.Code.Trim().ToUpper();
                novedades = novedades.Where(n => n.Code == code);
            }

            var consulta =
                from n in novedades
                join t in _uow.Rrhh.Maestros.Trabajadores.Query().AsNoTracking() on n.TrabajadorCode equals t.Code
                select new
                {
                    n.Id,
                    n.TrabajadorCode,
                    n.Code,
                    n.Amount,
                    n.RowVersion,
                    t.PaternalSurname,
                    t.MaternalSurname,
                    t.FirstNames
                };

            var total = await consulta.CountAsync(cancellationToken);
            var desc = request.SortDescending == true;

            consulta = request.SortBy?.ToLower() switch
            {
                "nombre" => desc
                    ? consulta.OrderByDescending(x => x.PaternalSurname).ThenByDescending(x => x.MaternalSurname).ThenByDescending(x => x.FirstNames).ThenBy(x => x.Code)
                    : consulta.OrderBy(x => x.PaternalSurname).ThenBy(x => x.MaternalSurname).ThenBy(x => x.FirstNames).ThenBy(x => x.Code),
                "codigo" => desc
                    ? consulta.OrderByDescending(x => x.Code).ThenBy(x => x.TrabajadorCode)
                    : consulta.OrderBy(x => x.Code).ThenBy(x => x.TrabajadorCode),
                "importe" => desc
                    ? consulta.OrderByDescending(x => x.Amount).ThenBy(x => x.TrabajadorCode)
                    : consulta.OrderBy(x => x.Amount).ThenBy(x => x.TrabajadorCode),
                _ => desc
                    ? consulta.OrderByDescending(x => x.TrabajadorCode).ThenBy(x => x.Code)
                    : consulta.OrderBy(x => x.TrabajadorCode).ThenBy(x => x.Code)
            };

            var filas = await consulta.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);

            var codes = filas.Select(f => f.Code).Distinct().ToList();
            var conceptos = (await _uow.Rrhh.Catalogos.Conceptos.Query().AsNoTracking()
                    .Where(c => codes.Contains(c.Code))
                    .Select(c => new { c.Code, c.Name })
                    .ToListAsync(cancellationToken))
                .ToDictionary(c => c.Code, c => c.Name);

            var items = filas.Select(x => new NovedadFila
            {
                Id = x.Id,
                TrabajadorCode = x.TrabajadorCode,
                TrabajadorName = string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                    .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                Code = x.Code.Trim(),
                Description = NovedadRules.Variables.GetValueOrDefault(x.Code.Trim())
                              ?? conceptos.GetValueOrDefault(x.Code) ?? x.Code,
                Amount = x.Amount,
                RowVersion = x.RowVersion
            }).ToList();

            return PagedResult<NovedadFila>.Create(items, total, page, size);
        }
    }

    /// <summary>Qué se puede ingresar: las variables semanales y los conceptos activos.</summary>
    public record CodigosNovedadQuery : IRequest<IReadOnlyList<CodigoNovedad>>;

    public record CodigoNovedad(string Code, string Name);

    public class CodigosNovedadQueryHandler : IRequestHandler<CodigosNovedadQuery, IReadOnlyList<CodigoNovedad>>
    {
        private readonly IUnitOfWork _uow;

        public CodigosNovedadQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<CodigoNovedad>> Handle(CodigosNovedadQuery request, CancellationToken cancellationToken)
        {
            var conceptos = await _uow.Rrhh.Catalogos.Conceptos.Query().AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Code)
                .Select(c => new CodigoNovedad(c.Code, c.Name))
                .ToListAsync(cancellationToken);

            return NovedadRules.Variables.Select(v => new CodigoNovedad(v.Key, v.Value))
                .Concat(conceptos)
                .ToList();
        }
    }
}
