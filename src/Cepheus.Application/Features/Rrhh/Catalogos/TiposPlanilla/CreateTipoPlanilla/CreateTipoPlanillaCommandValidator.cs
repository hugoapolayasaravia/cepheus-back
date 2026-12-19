using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposPlanilla.CreateTipoPlanilla
{
    public class CreateTipoPlanillaCommandValidator : AbstractValidator<CreateTipoPlanillaCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateTipoPlanillaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .Length(1).WithMessage("El código debe tener 1 caracteres.")
                .MustAsync(BeUniqueCode).WithMessage("Ya existe un tipo de planilla con ese código.");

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
        }

        private async Task<bool> BeUniqueCode(string code, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.TiposPlanilla.Query()
                .AnyAsync(t => t.Code == code.Trim().ToUpper(), cancellationToken);

        private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.TiposPlanilla.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower(), cancellationToken);
    }
}
