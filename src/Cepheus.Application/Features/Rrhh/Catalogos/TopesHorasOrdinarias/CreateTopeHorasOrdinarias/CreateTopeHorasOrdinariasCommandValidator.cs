using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.CreateTopeHorasOrdinarias
{
    public class CreateTopeHorasOrdinariasCommandValidator : AbstractValidator<CreateTopeHorasOrdinariasCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateTopeHorasOrdinariasCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .Length(2).WithMessage("El código debe tener 2 caracteres.")
                .MustAsync(BeUniqueCode).WithMessage("Ya existe un tope de horas ordinarias con ese código.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.")
                .MustAsync(BeUniqueName).WithMessage("Ya existe un tope de horas ordinarias con ese nombre.");

            RuleFor(x => x.Hours)
                .InclusiveBetween(0, 9999)
                .WithMessage("Horas tope debe estar entre 0 y 9999.");
        }

        private async Task<bool> BeUniqueCode(string code, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.TopesHorasOrdinarias.Query()
                .AnyAsync(t => t.Code == code.Trim().ToUpper(), cancellationToken);

        private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.TopesHorasOrdinarias.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower(), cancellationToken);
    }
}
