using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Rrhh.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.ConceptosCalculo
{
    internal static class ConceptoCalculoRules
    {
        public static async Task ExigirDelTipoAsync(IUnitOfWork uow, string trabajador, string tipo, CancellationToken ct)
        {
            var suTipo = await uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking()
                .Where(l => l.IsActive && l.TrabajadorCode == trabajador)
                .OrderByDescending(l => l.Id)
                .Select(l => l.TipoTrabajadorCode)
                .FirstOrDefaultAsync(ct);
            if (suTipo != tipo)
                throw new InvalidOperationException($"El trabajador {trabajador} no es del tipo elegido.");
        }
    }

    /// <summary>
    /// Id nulo = regla nueva. Sin trabajador vale para todo el tipo. Una regla propia sin fórmula significa que a
    /// esa persona no se le calcula el concepto. Al modificar solo cambia la fórmula.
    /// </summary>
    public record SaveConceptoCalculoCommand(
        int? Id, string TipoTrabajadorCode, string? TrabajadorCode, string ConceptoCode, string? FormulaCode,
        byte[]? RowVersion) : IRequest<Unit>;

    public class SaveConceptoCalculoCommandValidator : AbstractValidator<SaveConceptoCalculoCommand>
    {
        public SaveConceptoCalculoCommandValidator()
        {
            RuleFor(x => x.TipoTrabajadorCode).NotEmpty().MaximumLength(3).WithMessage("Elija el tipo de trabajador.");
            RuleFor(x => x.TrabajadorCode).MaximumLength(5);
            RuleFor(x => x.ConceptoCode).NotEmpty().MaximumLength(5).WithMessage("Elija el concepto.");
            RuleFor(x => x.FormulaCode).MaximumLength(3);
        }
    }

    public class SaveConceptoCalculoCommandHandler : IRequestHandler<SaveConceptoCalculoCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public SaveConceptoCalculoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(SaveConceptoCalculoCommand request, CancellationToken cancellationToken)
        {
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpper();
            var trabajador = string.IsNullOrWhiteSpace(request.TrabajadorCode) ? null : request.TrabajadorCode.Trim().ToUpper();
            var concepto = (request.ConceptoCode ?? string.Empty).Trim().ToUpper();
            var formula = string.IsNullOrWhiteSpace(request.FormulaCode) ? null : request.FormulaCode.Trim();
            var repo = _uow.Rrhh.Transacciones.PlanillaConceptosFormulas;

            PlanillaConceptoFormula? actual = null;
            if (request.Id is { } id)
            {
                actual = await repo.Query().FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
                         ?? throw new KeyNotFoundException("La regla ya no existe.");
                if (request.RowVersion is null || !actual.RowVersion.SequenceEqual(request.RowVersion))
                    throw new InvalidOperationException("Otro usuario modificó la regla. Vuelva a buscar.");
                tipo = actual.TipoTrabajadorCode;
                trabajador = actual.TrabajadorCode;
                concepto = actual.ConceptoCode;
            }

            if (trabajador is null && formula is null)
                throw new InvalidOperationException("Elija la fórmula.");

            if (formula is not null && !await _uow.Rrhh.Catalogos.FormulasPlanilla.Query()
                    .AnyAsync(f => f.Code == formula && f.TipoTrabajadorCode == tipo && f.IsActive, cancellationToken))
                throw new InvalidOperationException($"La fórmula {formula} no existe o no es de este tipo de trabajador.");

            if (actual is not null)
            {
                actual.FormulaCode = formula;
            }
            else
            {
                if (concepto.Length != 5 || !"ACP".Contains(concepto[0])
                    || !await _uow.Rrhh.Catalogos.Conceptos.Query().AnyAsync(c => c.Code == concepto && c.IsActive, cancellationToken))
                    throw new InvalidOperationException($"El concepto {concepto} no existe.");

                if (trabajador is not null)
                    await ConceptoCalculoRules.ExigirDelTipoAsync(_uow, trabajador, tipo, cancellationToken);

                if (await repo.Query().AnyAsync(
                        a => a.TipoTrabajadorCode == tipo && a.TrabajadorCode == trabajador && a.ConceptoCode == concepto,
                        cancellationToken))
                    throw new InvalidOperationException("Ese concepto ya está asignado. Modifique su fórmula.");

                await repo.AddAsync(new PlanillaConceptoFormula
                {
                    TipoTrabajadorCode = tipo,
                    TrabajadorCode = trabajador,
                    ConceptoCode = concepto,
                    FormulaCode = formula
                }, cancellationToken);
            }

            await _uow.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }

    public record DeleteConceptoCalculoCommand(int Id) : IRequest<Unit>;

    public class DeleteConceptoCalculoCommandHandler : IRequestHandler<DeleteConceptoCalculoCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public DeleteConceptoCalculoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(DeleteConceptoCalculoCommand request, CancellationToken cancellationToken)
        {
            var repo = _uow.Rrhh.Transacciones.PlanillaConceptosFormulas;
            var actual = await repo.Query().FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken)
                         ?? throw new KeyNotFoundException("La regla ya no existe.");
            repo.Remove(actual);
            await _uow.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
