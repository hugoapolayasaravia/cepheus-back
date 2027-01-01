using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.ProvisionBeneficios
{
    public class ListadoProvisionQuery : IRequest<ListadoProvisionResult>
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

    public record ListadoProvisionResult(
        PagedResult<ProvisionFila> Pagina,
        ProvisionTotales Totales,
        string? AsientoContable);    // solo se informa al filtrar por tipo de trabajador

    public record ProvisionTotales(decimal Cts, decimal Vacaciones, decimal Gratificacion, decimal Total);

    public class ProvisionFila
    {
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public decimal SueldoBasico { get; set; }
        public decimal OtrosIngresos { get; set; }
        public decimal Guardias { get; set; }
        public decimal Cts { get; set; }
        public decimal Vacaciones { get; set; }
        public decimal Gratificacion { get; set; }
        public decimal Total { get; set; }
    }

    public class ListadoProvisionQueryHandler : IRequestHandler<ListadoProvisionQuery, ListadoProvisionResult>
    {
        private readonly IUnitOfWork _uow;

        public ListadoProvisionQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ListadoProvisionResult> Handle(ListadoProvisionQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var month = (request.Month ?? string.Empty).Trim();
            var page = Math.Max(1, request.PageNumber ?? 1);
            var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

            var consulta = _uow.Rrhh.Transacciones.ProvisionesBeneficiosDetalle.Query().AsNoTracking()
                .Where(d => d.ProvisionBeneficio.Year == year && d.ProvisionBeneficio.Month == month);

            string? asiento = null;
            if (!string.IsNullOrWhiteSpace(request.TipoTrabajadorCode))
            {
                var tipo = request.TipoTrabajadorCode.Trim().ToUpper();
                consulta = consulta.Where(d => d.ProvisionBeneficio.TipoTrabajadorCode == tipo);
                asiento = (await ProvisionComun.BuscarAsync(_uow, year, month, tipo, cancellationToken))?.AsientoContable?.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.TrabajadorCode))
            {
                var code = request.TrabajadorCode.Trim().ToUpper();
                consulta = consulta.Where(d => d.TrabajadorCode == code);
            }

            var total = await consulta.CountAsync(cancellationToken);
            var sumas = await consulta
                .GroupBy(d => 1)
                .Select(g => new ProvisionTotales(
                    g.Sum(d => d.Cts), g.Sum(d => d.Vacaciones), g.Sum(d => d.Gratificacion), g.Sum(d => d.Total)))
                .FirstOrDefaultAsync(cancellationToken) ?? new ProvisionTotales(0, 0, 0, 0);

            var desc = request.SortDescending == true;
            consulta = request.SortBy?.ToLower() switch
            {
                "nombre" => desc
                    ? consulta.OrderByDescending(d => d.Trabajador.PaternalSurname).ThenByDescending(d => d.Trabajador.MaternalSurname).ThenByDescending(d => d.Trabajador.FirstNames)
                    : consulta.OrderBy(d => d.Trabajador.PaternalSurname).ThenBy(d => d.Trabajador.MaternalSurname).ThenBy(d => d.Trabajador.FirstNames),
                "total" => desc
                    ? consulta.OrderByDescending(d => d.Total).ThenBy(d => d.TrabajadorCode)
                    : consulta.OrderBy(d => d.Total).ThenBy(d => d.TrabajadorCode),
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
                    d.OtrosIngresos,
                    d.Guardias,
                    d.Cts,
                    d.Vacaciones,
                    d.Gratificacion,
                    d.Total
                })
                .ToListAsync(cancellationToken);

            var items = filas.Select(x => new ProvisionFila
            {
                TrabajadorCode = x.TrabajadorCode,
                TrabajadorName = string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                    .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                SueldoBasico = x.SueldoBasico,
                OtrosIngresos = x.OtrosIngresos,
                Guardias = x.Guardias,
                Cts = x.Cts,
                Vacaciones = x.Vacaciones,
                Gratificacion = x.Gratificacion,
                Total = x.Total
            }).ToList();

            return new ListadoProvisionResult(PagedResult<ProvisionFila>.Create(items, total, page, size), sumas, asiento);
        }
    }
}
