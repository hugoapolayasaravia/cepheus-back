using FluentValidation;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ProcesarPlanilla
{
    public class ProcesarPlanillaCommandValidator : AbstractValidator<ProcesarPlanillaCommand>
    {
        public ProcesarPlanillaCommandValidator()
        {
            RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
            RuleFor(x => x.WeekCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.TipoTrabajadorCode).NotEmpty().MaximumLength(3)
                .WithMessage("Elija el tipo de trabajador.");
        }
    }
}
