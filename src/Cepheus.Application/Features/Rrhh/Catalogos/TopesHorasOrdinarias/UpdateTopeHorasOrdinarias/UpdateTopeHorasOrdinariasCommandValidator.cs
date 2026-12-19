using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TopesHorasOrdinarias.UpdateTopeHorasOrdinarias
{
    public class UpdateTopeHorasOrdinariasCommandValidator : AbstractValidator<UpdateTopeHorasOrdinariasCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateTopeHorasOrdinariasCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .MaximumLength(2).WithMessage("El código no puede exceder los 2 caracteres.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.")
                .MustAsync(BeUniqueName).WithMessage("Ya existe un tope de horas ordinarias con ese nombre.");

            RuleFor(x => x.Hours)
                .InclusiveBetween(0, 9999)
                .WithMessage("Horas tope debe estar entre 0 y 9999.");

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");
        }

        private async Task<bool> BeUniqueName(UpdateTopeHorasOrdinariasCommand command, string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.TopesHorasOrdinarias.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower() && t.Code != command.Code, cancellationToken);
    }
}
