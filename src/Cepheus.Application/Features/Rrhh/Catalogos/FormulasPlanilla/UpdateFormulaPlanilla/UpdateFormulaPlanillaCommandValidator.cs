using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.FormulasPlanilla.UpdateFormulaPlanilla
{
    public class UpdateFormulaPlanillaCommandValidator : AbstractValidator<UpdateFormulaPlanillaCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateFormulaPlanillaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Código es obligatorio.")
                .Length(3).WithMessage("Código debe tener 3 caracteres.")
                .MaximumLength(3).WithMessage("Código no puede exceder los 3 caracteres.")
                .Matches(@"^[0-9]{3}$").WithMessage("El código son 3 dígitos.");

            RuleFor(x => x.FormulaType)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Tipo de fórmula es obligatorio.")
                .MaximumLength(3).WithMessage("Tipo de fórmula no puede exceder los 3 caracteres.")
                .Must(v => v == "001" || v == "002" || v == "003" || v == "004" || v == "005").WithMessage("Tipo de fórmula no es válido.");

            RuleFor(x => x.TipoTrabajadorCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Tipo de trabajador es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.TiposTrabajador.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Tipo de trabajador no existe.");

            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Nombre es obligatorio.")
                .MaximumLength(100).WithMessage("Nombre no puede exceder los 100 caracteres.");

            RuleFor(x => x.Expression)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Fórmula es obligatorio.")
                .MaximumLength(4000).WithMessage("Fórmula no puede exceder los 4000 caracteres.");

            RuleFor(x => x.PeriodsValue)
                .InclusiveBetween(0, 999)
                .WithMessage("Periodos debe estar entre 0 y 999.");

            RuleFor(x => x.AccountCode)
                .MaximumLength(20).WithMessage("Cuenta contable no puede exceder los 20 caracteres.")
                .When(x => !string.IsNullOrWhiteSpace(x.AccountCode));

            RuleFor(x => x.AnnexCode)
                .MaximumLength(10).WithMessage("Anexo contable no puede exceder los 10 caracteres.")
                .When(x => !string.IsNullOrWhiteSpace(x.AnnexCode));
        }

    }
}
