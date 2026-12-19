using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.UpdateTipoPlanilla
{
    public class UpdateTipoPlanillaCommandValidator : AbstractValidator<UpdateTipoPlanillaCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateTipoPlanillaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .MaximumLength(1).WithMessage("El código no puede exceder los 1 caracteres.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(50).WithMessage("El nombre no puede exceder los 50 caracteres.")
                .MustAsync(BeUniqueName).WithMessage("Ya existe un tipo de planilla con ese nombre.");

            RuleFor(x => x.HoursPerPeriod)
                .InclusiveBetween(0, 9999)
                .WithMessage("Horas ordinarias del periodo debe estar entre 0 y 9999.");

            RuleFor(x => x.DaysPerPeriod)
                .InclusiveBetween(0, 366)
                .WithMessage("Días del periodo debe estar entre 0 y 366.");

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");
        }

        private async Task<bool> BeUniqueName(UpdateTipoPlanillaCommand command, string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.TiposPlanilla.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower() && t.Code != command.Code, cancellationToken);
    }
}
