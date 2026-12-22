using FluentValidation;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.SaveHorariosSemanaLote
{
    public class SaveHorariosSemanaLoteCommandValidator : AbstractValidator<SaveHorariosSemanaLoteCommand>
    {
        public SaveHorariosSemanaLoteCommandValidator()
        {
            RuleFor(x => x.Year).InclusiveBetween(2000, 2100).WithMessage("El año no es válido.");

            RuleFor(x => x.WeekCode)
                .NotEmpty().WithMessage("La semana es obligatoria.")
                .Length(2).WithMessage("La semana debe tener 2 dígitos.");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("No hay cambios para grabar.")
                .Must(i => i.Count <= 2000).WithMessage("No se pueden grabar más de 2000 filas a la vez.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.TrabajadorCode).NotEmpty().WithMessage("Falta el código de un trabajador.");
                item.RuleFor(i => i.HorarioCode).MaximumLength(3).WithMessage("El código de horario tiene 3 caracteres.");
            });
        }
    }
}
