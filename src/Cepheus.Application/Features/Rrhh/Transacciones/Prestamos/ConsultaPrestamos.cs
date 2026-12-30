using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Prestamos
{
    public class ListadoPrestamosQuery : IRequest<PagedResult<PrestamoFila>>
    {
        public string? TrabajadorCode { get; set; }
        public string? Origen { get; set; }
        public string? Estado { get; set; }      // P = con saldo, C = cancelado, vacío = todos
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? SortBy { get; set; }      // trabajador | nombre | fecha | monto
        public bool? SortDescending { get; set; }
    }

    public class PrestamoFila
    {
        public int Id { get; set; }
        public string TrabajadorCode { get; set; } = default!;
        public string TrabajadorName { get; set; } = default!;
        public int Numero { get; set; }
        public string Origen { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public int Cuotas { get; set; }
        public decimal Saldo { get; set; }
    }

    public class ListadoPrestamosQueryHandler : IRequestHandler<ListadoPrestamosQuery, PagedResult<PrestamoFila>>
    {
        private readonly IUnitOfWork _uow;

        public ListadoPrestamosQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<PrestamoFila>> Handle(ListadoPrestamosQuery request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.PageNumber ?? 1);
            var size = Math.Clamp(request.PageSize ?? 25, 1, 200);

            var prestamos = _uow.Rrhh.Transacciones.Prestamos.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.TrabajadorCode))
            {
                var trabajador = request.TrabajadorCode.Trim().ToUpper();
                prestamos = prestamos.Where(p => p.TrabajadorCode == trabajador);
            }

            if (!string.IsNullOrWhiteSpace(request.Origen))
            {
                var origen = request.Origen.Trim();
                prestamos = prestamos.Where(p => p.Origen == origen);
            }

            var estado = request.Estado?.Trim().ToUpper();
            if (estado == "P") prestamos = prestamos.Where(p => p.Cuotas.Any(c => !c.Descontada && !c.ACuenta));
            else if (estado == "C") prestamos = prestamos.Where(p => !p.Cuotas.Any(c => !c.Descontada && !c.ACuenta));

            var consulta =
                from p in prestamos
                join t in _uow.Rrhh.Maestros.Trabajadores.Query().AsNoTracking() on p.TrabajadorCode equals t.Code
                select new
                {
                    p.Id,
                    p.TrabajadorCode,
                    p.Numero,
                    p.Origen,
                    p.Tipo,
                    p.Fecha,
                    p.Monto,
                    t.PaternalSurname,
                    t.MaternalSurname,
                    t.FirstNames
                };

            var total = await consulta.CountAsync(cancellationToken);
            var desc = request.SortDescending == true;

            consulta = request.SortBy?.ToLower() switch
            {
                "nombre" => desc
                    ? consulta.OrderByDescending(x => x.PaternalSurname).ThenByDescending(x => x.MaternalSurname).ThenByDescending(x => x.FirstNames).ThenByDescending(x => x.Numero)
                    : consulta.OrderBy(x => x.PaternalSurname).ThenBy(x => x.MaternalSurname).ThenBy(x => x.FirstNames).ThenByDescending(x => x.Numero),
                "trabajador" => desc
                    ? consulta.OrderByDescending(x => x.TrabajadorCode).ThenByDescending(x => x.Numero)
                    : consulta.OrderBy(x => x.TrabajadorCode).ThenByDescending(x => x.Numero),
                "monto" => desc
                    ? consulta.OrderByDescending(x => x.Monto).ThenBy(x => x.Id)
                    : consulta.OrderBy(x => x.Monto).ThenBy(x => x.Id),
                _ => desc
                    ? consulta.OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Id)
                    : consulta.OrderBy(x => x.Fecha).ThenBy(x => x.Id)
            };

            var filas = await consulta.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);

            var ids = filas.Select(f => f.Id).ToList();
            var cuotas = (await _uow.Rrhh.Transacciones.PrestamoCuotas.Query().AsNoTracking()
                    .Where(c => ids.Contains(c.PrestamoId))
                    .ToListAsync(cancellationToken))
                .ToLookup(c => c.PrestamoId);

            var items = filas.Select(x => new PrestamoFila
            {
                Id = x.Id,
                TrabajadorCode = x.TrabajadorCode,
                TrabajadorName = string.Join(' ', new[] { x.PaternalSurname, x.MaternalSurname, x.FirstNames }
                    .Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim())),
                Numero = x.Numero,
                Origen = x.Origen,
                Tipo = x.Tipo,
                Fecha = x.Fecha,
                Monto = x.Monto,
                Cuotas = cuotas[x.Id].Count(),
                Saldo = cuotas[x.Id].Where(c => !c.Descontada && !c.ACuenta).Sum(c => c.Monto)
            }).ToList();

            return PagedResult<PrestamoFila>.Create(items, total, page, size);
        }
    }

    public record GetPrestamoQuery(int Id) : IRequest<PrestamoDetalle>;

    public record CuotaDetalle(int Id, int Year, string WeekCode, decimal Monto, bool ACuenta, bool Descontada);

    public record PrestamoDetalle(
        int Id, string TrabajadorCode, int Numero, string Origen, string Tipo, DateTime Fecha, decimal Monto,
        byte[] RowVersion, IReadOnlyList<CuotaDetalle> Cuotas);

    public class GetPrestamoQueryHandler : IRequestHandler<GetPrestamoQuery, PrestamoDetalle>
    {
        private readonly IUnitOfWork _uow;

        public GetPrestamoQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PrestamoDetalle> Handle(GetPrestamoQuery request, CancellationToken cancellationToken)
        {
            var p = await _uow.Rrhh.Transacciones.Prestamos.Query().AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                    ?? throw new KeyNotFoundException("El préstamo ya no existe.");

            var cuotas = await _uow.Rrhh.Transacciones.PrestamoCuotas.Query().AsNoTracking()
                .Where(c => c.PrestamoId == p.Id)
                .OrderBy(c => c.Year).ThenBy(c => c.WeekCode).ThenBy(c => c.Numero)
                .Select(c => new CuotaDetalle(c.Id, c.Year, c.WeekCode, c.Monto, c.ACuenta, c.Descontada))
                .ToListAsync(cancellationToken);

            return new PrestamoDetalle(
                p.Id, p.TrabajadorCode, p.Numero, p.Origen, p.Tipo, p.Fecha, p.Monto, p.RowVersion, cuotas);
        }
    }

    /// <summary>Reparte un monto en cuotas iguales, una por semana a partir de la indicada.</summary>
    public record ProgramarCuotasQuery(int Year, string WeekCode, decimal Monto, int Cuotas)
        : IRequest<IReadOnlyList<CuotaProgramada>>;

    public record CuotaProgramada(int Year, string WeekCode, decimal Monto);

    public class ProgramarCuotasQueryHandler : IRequestHandler<ProgramarCuotasQuery, IReadOnlyList<CuotaProgramada>>
    {
        private readonly IUnitOfWork _uow;

        public ProgramarCuotasQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IReadOnlyList<CuotaProgramada>> Handle(ProgramarCuotasQuery request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var n = request.Cuotas;
            if (n < 1 || n > 260) throw new InvalidOperationException("El número de cuotas debe estar entre 1 y 260.");
            if (request.Monto <= 0) throw new InvalidOperationException("El monto a repartir debe ser mayor que cero.");

            // Las semanas de un solo día (corte de mes) se saltan, como en los préstamos anteriores.
            var semanas = (await _uow.Rrhh.Catalogos.SemanasPlanilla.Query().AsNoTracking()
                    .Where(s => s.IsActive && s.Year >= year)
                    .ToListAsync(cancellationToken))
                .Where(s => (s.Year > year || string.CompareOrdinal(s.Code, week) >= 0) && s.EndDate > s.StartDate)
                .OrderBy(s => s.Year).ThenBy(s => s.Code, StringComparer.Ordinal)
                .Take(n)
                .ToList();

            if (semanas.Count < n)
                throw new InvalidOperationException(
                    $"Solo hay {semanas.Count} semanas registradas desde la elegida. Cree las que faltan en Semanas de planilla.");

            var cuota = Math.Round(request.Monto / n, 2, MidpointRounding.AwayFromZero);
            var ultima = request.Monto - cuota * (n - 1);
            if (ultima <= 0) throw new InvalidOperationException("El monto es muy pequeño para tantas cuotas.");

            return semanas.Select((s, i) => new CuotaProgramada(s.Year, s.Code, i == n - 1 ? ultima : cuota)).ToList();
        }
    }
}
