using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijos.CreateControlFijo
{
    public class CreateControlFijoCommandValidator : AbstractValidator<CreateControlFijoCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateControlFijoCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .Length(3).WithMessage("El código debe tener 3 caracteres.")
                .MustAsync(BeUniqueCode).WithMessage("Ya existe un control fijo con ese código.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(60).WithMessage("El nombre no puede exceder los 60 caracteres.")
                .MustAsync(BeUniqueName).WithMessage("Ya existe un control fijo con ese nombre.");

            RuleFor(x => x.CalculationType)
                .NotEmpty().WithMessage("Tipo de cálculo es obligatoria.")
                .MaximumLength(1).WithMessage("Tipo de cálculo no puede exceder los 1 caracteres.")
                .Must(v => v == "P" || v == "M").WithMessage("Tipo de cálculo no es válido.");
        }

        private async Task<bool> BeUniqueCode(string code, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.ControlesFijos.Query()
                .AnyAsync(t => t.Code == code.Trim().ToUpper(), cancellationToken);

        private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.ControlesFijos.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower(), cancellationToken);
    }
}
