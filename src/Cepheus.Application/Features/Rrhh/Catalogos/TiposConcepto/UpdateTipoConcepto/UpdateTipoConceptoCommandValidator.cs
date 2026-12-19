using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.TiposConcepto.UpdateTipoConcepto
{
    public class UpdateTipoConceptoCommandValidator : AbstractValidator<UpdateTipoConceptoCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateTipoConceptoCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("El código es obligatorio.")
                .MaximumLength(4).WithMessage("El código no puede exceder los 4 caracteres.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.")
                .MustAsync(BeUniqueName).WithMessage("Ya existe un tipo de concepto con ese nombre.");

            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");
        }

        private async Task<bool> BeUniqueName(UpdateTipoConceptoCommand command, string name, CancellationToken cancellationToken)
            => !await _uow.Rrhh.Catalogos.TiposConcepto.Query()
                .AnyAsync(t => t.Name.ToLower() == name.Trim().ToLower() && t.Code != command.Code, cancellationToken);
    }
}
