using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Conceptos.CreateConcepto
{
    public class CreateConceptoCommandValidator : AbstractValidator<CreateConceptoCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateConceptoCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Código es obligatorio.")
                .Length(5).WithMessage("Código debe tener 5 caracteres.")
                .MaximumLength(5).WithMessage("Código no puede exceder los 5 caracteres.")
                .Matches(@"^[ACP][0-9]{4}$").WithMessage("El código es una letra (A, C o P) seguida de 4 dígitos. Ejemplo: A0002.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Nombre es obligatorio.")
                .MaximumLength(100).WithMessage("Nombre no puede exceder los 100 caracteres.");

            RuleFor(x => x.ShortName)
                .MaximumLength(30).WithMessage("Título corto no puede exceder los 30 caracteres.")
                .When(x => !string.IsNullOrWhiteSpace(x.ShortName));

            RuleFor(x => x.Code)
                .MustAsync(async (code, ct) => !await _uow.Rrhh.Catalogos.Conceptos.Query()
                    .AnyAsync(t => t.Code == code.Trim().ToUpper(), ct))
                .When(x => !string.IsNullOrWhiteSpace(x.Code))
                .WithMessage("Ya existe un registro con ese código.");
        }

    }
}
