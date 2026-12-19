using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.AfpTasas.UpdateAfpTasa
{
    public class UpdateAfpTasaCommandValidator : AbstractValidator<UpdateAfpTasaCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateAfpTasaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador es obligatorio.");
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

            RuleFor(x => x.AfpCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("AFP es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.Afps.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("AFP no existe.");

            RuleFor(x => x.ValidFrom)
                .NotEmpty().WithMessage("Vigente desde es obligatoria.");

            RuleFor(x => x.MandatoryContribution)
                .InclusiveBetween(0, 100)
                .WithMessage("Aporte obligatorio (%) debe estar entre 0 y 100.");

            RuleFor(x => x.DisabilityInsurance)
                .InclusiveBetween(0, 100)
                .WithMessage("Seguro de invalidez (%) debe estar entre 0 y 100.");

            RuleFor(x => x.VariableCommission)
                .InclusiveBetween(0, 100)
                .WithMessage("Comisión variable (%) debe estar entre 0 y 100.");

            RuleFor(x => x.FixedCommission)
                .InclusiveBetween(0m, 99999m)
                .When(x => x.FixedCommission.HasValue)
                .WithMessage("Comisión fija (monto) debe estar entre 0 y 99999.");

            RuleFor(x => x.BalanceCommission)
                .InclusiveBetween(0m, 100m)
                .When(x => x.BalanceCommission.HasValue)
                .WithMessage("Comisión sobre saldo (%) debe estar entre 0 y 100.");

            RuleFor(x => x.ValidTo)
                .GreaterThanOrEqualTo(x => x.ValidFrom)
                .When(x => x.ValidTo.HasValue)
                .WithMessage("La fecha final no puede ser anterior a la inicial.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await NoOverlap(c, ct))
                .WithName("Vigencia")
                .WithMessage("Ya existe una tasa vigente para esa AFP en ese rango de fechas.");
        }

        private async Task<bool> NoOverlap(UpdateAfpTasaCommand c, CancellationToken ct)
        {
            var desde = c.ValidFrom.Date;
            var hasta = c.ValidTo?.Date ?? new DateTime(9999, 12, 31);
            return !await _uow.Rrhh.Catalogos.AfpTasas.Query().AnyAsync(t =>
                t.AfpCode == c.AfpCode.Trim().ToUpper() && t.IsActive && t.Id != c.Id
                && t.ValidFrom <= hasta && (t.ValidTo == null || t.ValidTo >= desde), ct);
        }

    }
}
