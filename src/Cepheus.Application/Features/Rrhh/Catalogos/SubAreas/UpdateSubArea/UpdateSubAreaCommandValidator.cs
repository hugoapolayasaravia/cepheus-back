using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreas.UpdateSubArea
{
    public class UpdateSubAreaCommandValidator : AbstractValidator<UpdateSubAreaCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSubAreaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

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
        }

    }
}
