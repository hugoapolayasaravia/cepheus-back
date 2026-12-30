using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using Cepheus.Domain.Rrhh.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Novedades
{
    /// <summary>
    /// Id nulo = nueva. Al modificar solo cambia el importe. WeekCode es la semana o, si Mensual, el mes (01 a 12).
    /// </summary>
    public record SaveNovedadCommand(
        int? Id, int Year, string WeekCode, string TrabajadorCode, string Code, decimal Amount, byte[]? RowVersion,
        bool Mensual = false)
        : IRequest<Unit>;

    public class SaveNovedadCommandValidator : AbstractValidator<SaveNovedadCommand>
    {
        public SaveNovedadCommandValidator()
        {
            RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
            RuleFor(x => x.WeekCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.TrabajadorCode).NotEmpty().MaximumLength(5).WithMessage("Elija el trabajador.");
            RuleFor(x => x.Code).NotEmpty().MaximumLength(5).WithMessage("Elija el concepto.");
            RuleFor(x => x.Amount).GreaterThan(0).LessThan(10_000_000).WithMessage("El importe debe ser mayor que cero.");
        }
    }

    public class SaveNovedadCommandHandler : IRequestHandler<SaveNovedadCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public SaveNovedadCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(SaveNovedadCommand request, CancellationToken cancellationToken)
        {
            var year = request.Year;
            var week = (request.WeekCode ?? string.Empty).Trim();
            var trabajador = (request.TrabajadorCode ?? string.Empty).Trim().ToUpper();
            var code = (request.Code ?? string.Empty).Trim().ToUpper();
            var repo = _uow.Rrhh.Transacciones.PlanillaNovedades;

            if (request.Id is { } id)
            {
                var actual = await repo.Query().FirstOrDefaultAsync(n => n.Id == id, cancellationToken)
                             ?? throw new KeyNotFoundException("La novedad ya no existe.");
                if (request.RowVersion is null || !actual.RowVersion.SequenceEqual(request.RowVersion))
                    throw new InvalidOperationException("Otro usuario modificó la novedad. Vuelva a buscar.");

                await NovedadRules.ExigirSemanaAbiertaAsync(_uow, actual.Year, actual.WeekCode, actual.TrabajadorCode, cancellationToken);
                actual.Amount = request.Amount;
            }
            else
            {
                if (!await _uow.Rrhh.Maestros.Trabajadores.Query().AnyAsync(t => t.Code == trabajador, cancellationToken))
                    throw new KeyNotFoundException($"El trabajador {trabajador} no existe.");

                // La semana 10 y el mes 10 comparten código: la persona debe corresponder al periodo elegido.
                var tipo = await NovedadRules.TipoAsync(_uow, trabajador, cancellationToken) ?? string.Empty;
                var periodo = await PeriodoPlanilla.ResolverAsync(_uow, year, week, tipo, cancellationToken);
                if (periodo.Mensual != request.Mensual)
                    throw new InvalidOperationException(periodo.Mensual
                        ? $"El trabajador {trabajador} se paga por mes. Elija arriba su tipo de trabajador."
                        : $"El trabajador {trabajador} se paga por semana. Elija arriba su tipo de trabajador.");

                if (!NovedadRules.Variables.ContainsKey(code)
                    && !await _uow.Rrhh.Catalogos.Conceptos.Query().AnyAsync(c => c.Code == code && c.IsActive, cancellationToken))
                    throw new InvalidOperationException($"El código {code} no es un concepto ni una variable de planilla.");

                await NovedadRules.ExigirSemanaAbiertaAsync(_uow, year, week, trabajador, cancellationToken);

                if (await repo.Query().AnyAsync(
                        n => n.Year == year && n.WeekCode == week && n.TrabajadorCode == trabajador && n.Code == code,
                        cancellationToken))
                    throw new InvalidOperationException("Esa persona ya tiene ese concepto en el periodo. Modifique el importe.");

                await repo.AddAsync(new PlanillaNovedad
                {
                    Year = year,
                    WeekCode = week,
                    TrabajadorCode = trabajador,
                    Code = code,
                    Amount = request.Amount
                }, cancellationToken);
            }

            await _uow.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }

    public record DeleteNovedadCommand(int Id) : IRequest<Unit>;

    public class DeleteNovedadCommandHandler : IRequestHandler<DeleteNovedadCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public DeleteNovedadCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(DeleteNovedadCommand request, CancellationToken cancellationToken)
        {
            var repo = _uow.Rrhh.Transacciones.PlanillaNovedades;
            var actual = await repo.Query().FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken)
                         ?? throw new KeyNotFoundException("La novedad ya no existe.");

            await NovedadRules.ExigirSemanaAbiertaAsync(_uow, actual.Year, actual.WeekCode, actual.TrabajadorCode, cancellationToken);
            repo.Remove(actual);
            await _uow.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
