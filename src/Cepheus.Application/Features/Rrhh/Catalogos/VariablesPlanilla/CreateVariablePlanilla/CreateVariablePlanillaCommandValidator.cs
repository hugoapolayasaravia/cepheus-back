using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.VariablesPlanilla.CreateVariablePlanilla
{
    public class CreateVariablePlanillaCommandValidator : AbstractValidator<CreateVariablePlanillaCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateVariablePlanillaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Código es obligatorio.")
                .Length(3).WithMessage("Código debe tener 3 caracteres.")
                .MaximumLength(3).WithMessage("Código no puede exceder los 3 caracteres.")
                .Matches(@"^[A-Z0-9]{3}$").WithMessage("El código son 3 letras o dígitos.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Nombre es obligatorio.")
                .MaximumLength(100).WithMessage("Nombre no puede exceder los 100 caracteres.");

            RuleFor(x => x.Kind)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Clase es obligatorio.")
                .MaximumLength(1).WithMessage("Clase no puede exceder los 1 caracteres.")
                .Must(v => v == "F" || v == "C" || v == "A").WithMessage("Clase no es válido.");

            RuleFor(x => x.Value)
                .InclusiveBetween(-999999999m, 999999999m)
                .When(x => x.Value.HasValue)
                .WithMessage("Valor (solo fijas) debe estar entre -999999999 y 999999999.");

            RuleFor(x => x.ConceptType)
                .MaximumLength(1).WithMessage("Tipo de concepto (solo acumuladas) no puede exceder los 1 caracteres.")
                .Must(v => v == "A" || v == "C" || v == "P").WithMessage("Tipo de concepto (solo acumuladas) no es válido.")
                .When(x => !string.IsNullOrWhiteSpace(x.ConceptType));

            RuleFor(x => x.Definition)
                .MaximumLength(1000).WithMessage("Definición (expresión o códigos de conceptos) no puede exceder los 1000 caracteres.")
                .When(x => !string.IsNullOrWhiteSpace(x.Definition));

            RuleFor(x => x)
                .Must(c => c.Kind.Trim().ToUpper() != "C" || !string.IsNullOrWhiteSpace(c.Definition))
                .When(x => !string.IsNullOrWhiteSpace(x.Kind))
                .WithName("Definición")
                .WithMessage("Una variable calculada necesita su expresión en la definición.");

            RuleFor(x => x)
                .Must(c => c.Kind.Trim().ToUpper() != "A" || (!string.IsNullOrWhiteSpace(c.ConceptType) && !string.IsNullOrWhiteSpace(c.Definition)))
                .When(x => !string.IsNullOrWhiteSpace(x.Kind))
                .WithName("Definición")
                .WithMessage("Una variable acumulada necesita el tipo de concepto y los códigos de conceptos (separados por coma).");

            RuleFor(x => x.Code)
                .MustAsync(async (code, ct) => !await _uow.Rrhh.Catalogos.VariablesPlanilla.Query()
                    .AnyAsync(t => t.Code == code.Trim().ToUpper(), ct))
                .When(x => !string.IsNullOrWhiteSpace(x.Code))
                .WithMessage("Ya existe un registro con ese código.");
        }

    }
}
