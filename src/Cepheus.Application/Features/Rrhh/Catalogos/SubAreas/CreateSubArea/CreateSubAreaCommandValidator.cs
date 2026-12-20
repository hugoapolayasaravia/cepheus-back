using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.CreateSubArea
{
    public class CreateSubAreaCommandValidator : AbstractValidator<CreateSubAreaCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateSubAreaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Código es obligatorio.")
                .Length(3).WithMessage("Código debe tener 3 caracteres.")
                .MaximumLength(3).WithMessage("Código no puede exceder los 3 caracteres.")
                .Matches(@"^[0-9]{3}$").WithMessage("El código son 3 dígitos.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Nombre es obligatorio.")
                .MaximumLength(150).WithMessage("Nombre no puede exceder los 150 caracteres.");

            RuleFor(x => x.Code)
                .MustAsync(async (code, ct) => !await _uow.Rrhh.Catalogos.SubAreas.Query()
                    .AnyAsync(t => t.Code == code.Trim().ToUpper(), ct))
                .When(x => !string.IsNullOrWhiteSpace(x.Code))
                .WithMessage("Ya existe un registro con ese código.");
        }

    }
}
