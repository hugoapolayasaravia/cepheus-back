using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.UpdateControlFijo
{
    public class UpdateControlFijoCommandValidator : AbstractValidator<UpdateControlFijoCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateControlFijoCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .MaximumLength(3).WithMessage("El código no puede exceder los 3 caracteres.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres.")
                .MustAsync(BeUniqueName).WithMessage("Ya existe un control fijo con ese nombre.");

            RuleFor(x => x.CalculationType)
                .NotEmpty().WithMessage("Tipo de cálculo es obligatoria.")
                .MaximumLength(1).WithMessage("Tipo de cálculo no puede exceder los 1 caracteres.")
                .Must(v => v == "P" || v == "M").WithMessage("Tipo de cálculo no es válido.");

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");
        }

        private async Task<bool> BeUniqueName(UpdateControlFijoCommand command, string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.ControlesFijos.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower() && t.Code != command.Code, cancellationToken);
    }
}
