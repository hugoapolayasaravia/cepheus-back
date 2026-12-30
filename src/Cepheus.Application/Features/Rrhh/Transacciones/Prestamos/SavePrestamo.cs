using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using Cepheus.Application.Features.Rrhh.Transacciones.Novedades;
using Cepheus.Domain.Rrhh.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Prestamos
{
    public record CuotaInput(int? Id, int Year, string WeekCode, decimal Monto, bool ACuenta);

    /// <summary>Id nulo = nuevo. Al modificar no cambia el trabajador.</summary>
    public record SavePrestamoCommand(
        int? Id, string TrabajadorCode, string Origen, string Tipo, DateTime Fecha, decimal Monto,
        IReadOnlyList<CuotaInput> Cuotas, byte[]? RowVersion) : IRequest<int>;

    public class SavePrestamoCommandValidator : AbstractValidator<SavePrestamoCommand>
    {
        public SavePrestamoCommandValidator()
        {
            RuleFor(x => x.TrabajadorCode).NotEmpty().MaximumLength(5).WithMessage("Elija el trabajador.");
            RuleFor(x => x.Origen).NotEmpty().MaximumLength(3).WithMessage("Elija el origen.");
            RuleFor(x => x.Tipo).NotEmpty().MaximumLength(3).WithMessage("Elija el tipo.");
            RuleFor(x => x.Monto).GreaterThan(0).LessThan(10_000_000).WithMessage("El monto debe ser mayor que cero.");
            RuleFor(x => x.Cuotas).NotEmpty().WithMessage("Genere las cuotas.");
            RuleForEach(x => x.Cuotas).ChildRules(c =>
            {
                c.RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
                c.RuleFor(x => x.WeekCode).NotEmpty().MaximumLength(2);
                c.RuleFor(x => x.Monto).GreaterThanOrEqualTo(0);
            });
        }
    }

    public class SavePrestamoCommandHandler : IRequestHandler<SavePrestamoCommand, int>
    {
        private readonly IUnitOfWork _uow;

        public SavePrestamoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> Handle(SavePrestamoCommand request, CancellationToken cancellationToken)
        {
            var trabajador = (request.TrabajadorCode ?? string.Empty).Trim().ToUpper();
            var origen = (request.Origen ?? string.Empty).Trim();
            var tipo = (request.Tipo ?? string.Empty).Trim();
            var repo = _uow.Rrhh.Transacciones.Prestamos;

            if (!PrestamoRules.Origenes.ContainsKey(origen)) throw new InvalidOperationException("El origen no existe.");
            if (!PrestamoRules.Tipos.ContainsKey(tipo)) throw new InvalidOperationException("El tipo de préstamo no existe.");

            var entradas = request.Cuotas
                .Select(c => c with { WeekCode = c.WeekCode.Trim().PadLeft(2, '0') })
                .OrderBy(c => c.Year).ThenBy(c => c.WeekCode, StringComparer.Ordinal)
                .ToList();

            if (entradas.Sum(c => c.Monto) != request.Monto)
                throw new InvalidOperationException(
                    $"Las cuotas suman {entradas.Sum(c => c.Monto):0.00} y el préstamo es de {request.Monto:0.00}.");
            if (entradas.GroupBy(c => (c.Year, c.WeekCode)).Any(g => g.Count() > 1))
                throw new InvalidOperationException("Hay dos cuotas en la misma semana.");

            Prestamo prestamo;
            if (request.Id is { } id)
            {
                prestamo = await repo.Query().Include(p => p.Cuotas).FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
                           ?? throw new KeyNotFoundException("El préstamo ya no existe.");
                if (request.RowVersion is null || !prestamo.RowVersion.SequenceEqual(request.RowVersion))
                    throw new InvalidOperationException("Otro usuario modificó el préstamo. Vuelva a buscar.");
                trabajador = prestamo.TrabajadorCode;
                // Cambiar solo cuotas también debe mover la versión del préstamo.
                prestamo.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                if (!await _uow.Rrhh.Maestros.Trabajadores.Query().AnyAsync(t => t.Code == trabajador, cancellationToken))
                    throw new KeyNotFoundException($"El trabajador {trabajador} no existe.");

                var ultimo = await repo.Query().Where(p => p.TrabajadorCode == trabajador)
                    .Select(p => (int?)p.Numero).MaxAsync(cancellationToken);
                prestamo = new Prestamo { TrabajadorCode = trabajador, Numero = (ultimo ?? 0) + 1 };
            }

            var actuales = prestamo.Cuotas.ToDictionary(c => c.Id);
            var origenCambia = request.Id is not null && prestamo.Origen != origen;
            if (origenCambia && actuales.Values.Any(c => c.Descontada))
                throw new InvalidOperationException("No se puede cambiar el origen: ya hay cuotas descontadas.");

            var quedan = new HashSet<int>(entradas.Where(c => c.Id is not null).Select(c => c.Id!.Value));
            if (quedan.Any(i => !actuales.ContainsKey(i)))
                throw new InvalidOperationException("Las cuotas cambiaron. Vuelva a abrir el préstamo.");

            foreach (var quitada in actuales.Values.Where(c => !quedan.Contains(c.Id)).ToList())
            {
                if (quitada.Descontada)
                    throw new InvalidOperationException($"La cuota de la semana {quitada.WeekCode} de {quitada.Year} ya fue descontada.");
                await ExigirAbiertaAsync(quitada.Year, quitada.WeekCode, trabajador, cancellationToken);
                prestamo.Cuotas.Remove(quitada);
            }

            var numero = 0;
            foreach (var entrada in entradas)
            {
                numero++;
                var cuota = entrada.Id is { } cid ? actuales[cid] : null;
                var cambia = cuota is null || cuota.Year != entrada.Year || cuota.WeekCode != entrada.WeekCode
                             || cuota.Monto != entrada.Monto || cuota.ACuenta != entrada.ACuenta;

                if (cuota is { Descontada: true })
                {
                    if (cambia)
                        throw new InvalidOperationException($"La cuota de la semana {cuota.WeekCode} de {cuota.Year} ya fue descontada.");
                    cuota.Numero = numero;
                    continue;
                }

                if (cambia)
                {
                    await ContextoSemana.SemanaAsync(_uow, entrada.Year, entrada.WeekCode, cancellationToken);
                    await ExigirAbiertaAsync(entrada.Year, entrada.WeekCode, trabajador, cancellationToken);
                    if (cuota is not null)
                        await ExigirAbiertaAsync(cuota.Year, cuota.WeekCode, trabajador, cancellationToken);
                }

                if (cuota is null)
                {
                    cuota = new PrestamoCuota();
                    prestamo.Cuotas.Add(cuota);
                }

                cuota.Numero = numero;
                cuota.Year = entrada.Year;
                cuota.WeekCode = entrada.WeekCode;
                cuota.Monto = entrada.Monto;
                cuota.ACuenta = entrada.ACuenta;
                if (cambia || origenCambia) cuota.EnPlanilla = false;
            }

            prestamo.Origen = origen;
            prestamo.Tipo = tipo;
            prestamo.Fecha = request.Fecha.Date;
            prestamo.Monto = request.Monto;

            if (request.Id is null) await repo.AddAsync(prestamo, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
            return prestamo.Id;
        }

        private Task ExigirAbiertaAsync(int year, string week, string trabajador, CancellationToken ct)
            => NovedadRules.ExigirSemanaAbiertaAsync(_uow, year, week, trabajador, ct);
    }

    public record DeletePrestamoCommand(int Id) : IRequest<Unit>;

    public class DeletePrestamoCommandHandler : IRequestHandler<DeletePrestamoCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public DeletePrestamoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(DeletePrestamoCommand request, CancellationToken cancellationToken)
        {
            var repo = _uow.Rrhh.Transacciones.Prestamos;
            var prestamo = await repo.Query().Include(p => p.Cuotas)
                               .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
                           ?? throw new KeyNotFoundException("El préstamo ya no existe.");

            if (prestamo.Cuotas.Any(c => c.Descontada))
                throw new InvalidOperationException("No se puede eliminar: el préstamo ya tiene cuotas descontadas.");

            foreach (var c in prestamo.Cuotas)
                await NovedadRules.ExigirSemanaAbiertaAsync(_uow, c.Year, c.WeekCode, prestamo.TrabajadorCode, cancellationToken);

            repo.Remove(prestamo);
            await _uow.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
