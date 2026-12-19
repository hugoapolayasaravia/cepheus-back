using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.MotivosDia.UpdateMotivoDia
{
    public class UpdateMotivoDiaCommandValidator : AbstractValidator<UpdateMotivoDiaCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateMotivoDiaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .MaximumLength(2).WithMessage("El código no puede exceder los 2 caracteres.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(50).WithMessage("El nombre no puede exceder los 50 caracteres.")
                .MustAsync(BeUniqueName).WithMessage("Ya existe un motivo de día con ese nombre.");

            RuleFor(x => x.Abbreviation)
                .NotEmpty().WithMessage("Abreviatura es obligatoria.")
                .MaximumLength(5).WithMessage("Abreviatura no puede exceder los 5 caracteres.");

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");
        }

        private async Task<bool> BeUniqueName(UpdateMotivoDiaCommand command, string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.MotivosDia.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower() && t.Code != command.Code, cancellationToken);
    }
}
