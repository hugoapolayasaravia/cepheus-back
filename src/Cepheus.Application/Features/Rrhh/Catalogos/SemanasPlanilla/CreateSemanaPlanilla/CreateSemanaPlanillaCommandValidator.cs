using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SemanasPlanilla.CreateSemanaPlanilla
{
    public class CreateSemanaPlanillaCommandValidator : AbstractValidator<CreateSemanaPlanillaCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateSemanaPlanillaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Year)
                .InclusiveBetween(2000, 2100)
                .WithMessage("Año debe estar entre 2000 y 2100.");

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("N.º de semana es obligatorio.")
                .Length(2).WithMessage("N.º de semana debe tener 2 caracteres.")
                .MaximumLength(2).WithMessage("N.º de semana no puede exceder los 2 caracteres.")
                .Matches(@"^(0[1-9]|[1-9][0-9])$").WithMessage("El número de semana va de 01 a 99.");

            RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .WithMessage("La fecha final no puede ser anterior a la inicial.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unica(c, ct))
                .WithName("Semana")
                .WithMessage("Ya existe esa semana para ese año.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await SinCruce(c, ct))
                .WithName("Fechas")
                .WithMessage("Las fechas se cruzan con otra semana ya registrada.");
        }

        private async Task<bool> Unica(CreateSemanaPlanillaCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.SemanasPlanilla.Query().AnyAsync(t =>
                t.Year == c.Year && t.Code == c.Code.Trim() && t.Id != 0, ct);

        private async Task<bool> SinCruce(CreateSemanaPlanillaCommand c, CancellationToken ct)
        {
            var desde = c.StartDate.Date;
            var hasta = c.EndDate.Date;
            return !await _uow.Rrhh.Catalogos.SemanasPlanilla.Query().AnyAsync(t =>
                t.IsActive && t.Id != 0 && t.StartDate <= hasta && t.EndDate >= desde, ct);
        }

    }
}
