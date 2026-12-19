using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosAfectaciones.CreateConceptoAfectacion
{
    public class CreateConceptoAfectacionCommandValidator : AbstractValidator<CreateConceptoAfectacionCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateConceptoAfectacionCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.ConceptoCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Ingreso (base) es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.Conceptos.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Ingreso (base) no existe.");

            RuleFor(x => x.Side)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Quién paga es obligatorio.")
                .MaximumLength(1).WithMessage("Quién paga no puede exceder los 1 caracteres.")
                .Must(v => v == "E" || v == "T").WithMessage("Quién paga no es válido.");

            RuleFor(x => x.AfectoConceptoCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Aporte o descuento afectado es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.Conceptos.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Aporte o descuento afectado no existe.");

            RuleFor(x => x.ConceptoCode)
                .Must(c => c.Trim().ToUpper().StartsWith("A"))
                .When(x => !string.IsNullOrWhiteSpace(x.ConceptoCode))
                .WithMessage("El concepto base debe ser un ingreso (código que empieza con A).");

            RuleFor(x => x)
                .Must(c => (c.Side.Trim().ToUpper() == "E" && c.AfectoConceptoCode.Trim().ToUpper().StartsWith("P"))
                        || (c.Side.Trim().ToUpper() == "T" && c.AfectoConceptoCode.Trim().ToUpper().StartsWith("C")))
                .When(x => !string.IsNullOrWhiteSpace(x.Side) && !string.IsNullOrWhiteSpace(x.AfectoConceptoCode))
                .WithName("Afecta a")
                .WithMessage("Si paga el empleador debe ser un aporte (P); si paga el trabajador, un descuento (C).");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Afectación")
                .WithMessage("Esa afectación ya está registrada.");
        }

        private async Task<bool> Unico(CreateConceptoAfectacionCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.ConceptosAfectaciones.Query().AnyAsync(t =>
                t.ConceptoCode == c.ConceptoCode.Trim().ToUpper() && t.Side == c.Side.Trim().ToUpper()
                && t.AfectoConceptoCode == c.AfectoConceptoCode.Trim().ToUpper() && t.Id != 0, ct);

    }
}
