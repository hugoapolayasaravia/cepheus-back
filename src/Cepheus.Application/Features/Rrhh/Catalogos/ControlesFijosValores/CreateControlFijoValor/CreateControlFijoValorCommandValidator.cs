using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ControlesFijosValores.CreateControlFijoValor
{
    public class CreateControlFijoValorCommandValidator : AbstractValidator<CreateControlFijoValorCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateControlFijoValorCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.ControlFijoCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Control fijo es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.ControlesFijos.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Control fijo no existe.");

            RuleFor(x => x.Value)
                .InclusiveBetween(0, 999999999)
                .WithMessage("Valor debe estar entre 0 y 999999999.");

            RuleFor(x => x.ValidFrom)
                .NotEmpty().WithMessage("Vigente desde es obligatoria.");

            RuleFor(x => x.ValidTo)
                .GreaterThanOrEqualTo(x => x.ValidFrom)
                .When(x => x.ValidTo.HasValue)
                .WithMessage("La fecha final no puede ser anterior a la inicial.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await NoOverlap(c, ct))
                .WithName("Vigencia")
                .WithMessage("Ya existe un valor vigente para ese control en ese rango de fechas.");
        }

        private async Task<bool> NoOverlap(CreateControlFijoValorCommand c, CancellationToken ct)
        {
            var desde = c.ValidFrom.Date;
            var hasta = c.ValidTo?.Date ?? new DateTime(9999, 12, 31);
            return !await _uow.Rrhh.Catalogos.ControlesFijosValores.Query().AnyAsync(t =>
                t.ControlFijoCode == c.ControlFijoCode.Trim().ToUpper() && t.IsActive && t.Id != 0
                && t.ValidFrom <= hasta && (t.ValidTo == null || t.ValidTo >= desde), ct);
        }

    }
}
