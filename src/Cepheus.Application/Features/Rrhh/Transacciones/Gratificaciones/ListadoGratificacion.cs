using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Gratificaciones
{
    public class ListadoGratificacionQuery : IRequest<ListadoGratificacionResult>
    {
        public int Year { get; set; }
        public string Month { get; set; } = default!;
        public string? TipoTrabajadorCode { get; set; }
        public string? TrabajadorCode { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SortBy { get; set; }      // trabajador | nombre | total
        public bool? SortDescending { get; set; }
    }

    public record ListadoGratificacionResult(PagedResult<GratificacionFila> Pagina, decimal Total);

    public class GratificacionFila
    {
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public decimal SueldoBasico { get; set; }
        public decimal AsignacionFamiliar { get; set; }
        public decimal Promedios { get; set; }
        public decimal Base { get; set; }
        public int Meses { get; set; }
        public int Dias { get; set; }
        public decimal Importe { get; set; }
    }

    public class ListadoGratificacionQueryHandler
        : IRequestHandler<ListadoGratificacionQuery, ListadoGratificacionResult>
    {
        private readonly IUnitOfWork _uow;

        public ListadoGratificacionQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ListadoGratificacionResult> Handle(
            ListadoGratificacionQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var month = (request.Month ?? string.Empty).Trim();
            var page = Math.Max(1, request.PageNumber ?? 1);
            var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

            var consulta = _uow.Rrhh.Transacciones.GratificacionesDetalle.Query().AsNoTracking()
                .Where(d => d.Gratificacion.Year == year && d.Gratificacion.Month == month);

            if (!string.IsNullOrWhiteSpace(request.TipoTrabajadorCode))
            {
                var tipo = request.TipoTrabajadorCode.Trim().ToUpper();
                consulta = consulta.Where(d => d.Gratificacion.TipoTrabajadorCode == tipo);
            }

            if (!string.IsNullOrWhiteSpace(request.TrabajadorCode))
            {
                var code = request.TrabajadorCode.Trim().ToUpper();
                consulta = consulta.Where(d => d.TrabajadorCode == code);
            }

            var total = await consulta.CountAsync(cancellationToken);
            var suma = await consulta.SumAsync(d => (decimal?)d.Importe, cancellationToken) ?? 0m;

            var desc = request.SortDescending == true;
            consulta = request.SortBy?.ToLower() switch
            {
                "nombre" => desc
                    ? consulta.OrderByDescending(d => d.Trabajador.PaternalSurname).ThenByDescending(d => d.Trabajador.MaternalSurname).ThenByDescending(d => d.Trabajador.FirstNames)
                    : consulta.OrderBy(d => d.Trabajador.PaternalSurname).ThenBy(d => d.Trabajador.MaternalSurname).ThenBy(d => d.Trabajador.FirstNames),
                "total" => desc
                    ? consulta.OrderByDescending(d => d.Importe).ThenBy(d => d.TrabajadorCode)
                    : consulta.OrderBy(d => d.Importe).ThenBy(d => d.TrabajadorCode),
                _ => desc
                    ? consulta.OrderByDescending(d => d.TrabajadorCode)
                    : consulta.OrderBy(d => d.TrabajadorCode)
            };

            var filas = await consulta.Skip((page - 1) * size).Take(size)
                .Select(d => new
                {
                    d.TrabajadorCode,
                    d.Trabajador.PaternalSurname,
                    d.Trabajador.MaternalSurname,
                    d.Trabajador.FirstNames,
                    d.SueldoBasico,
                    d.AsignacionFamiliar,
                    d.Promedios,
                    d.Base,
                    d.Meses,
                    d.Dias,
                    d.Importe
                })
                .ToListAsync(cancellationToken);

            var items = filas.Select(x => new GratificacionFila
            {
                TrabajadorCode = x.TrabajadorCode,
                TrabajadorName = string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                    .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                SueldoBasico = x.SueldoBasico,
                AsignacionFamiliar = x.AsignacionFamiliar,
                Promedios = x.Promedios,
                Base = x.Base,
                Meses = x.Meses,
                Dias = x.Dias,
                Importe = x.Importe
            }).ToList();

            return new ListadoGratificacionResult(PagedResult<GratificacionFila>.Create(items, total, page, size), suma);
        }
    }
}
