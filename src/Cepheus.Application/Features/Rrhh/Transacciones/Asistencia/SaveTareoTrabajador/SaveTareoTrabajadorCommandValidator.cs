using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using FluentValidation;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.SaveTareoTrabajador
{
    public class SaveTareoTrabajadorCommandValidator : AbstractValidator<SaveTareoTrabajadorCommand>
    {
        public SaveTareoTrabajadorCommandValidator()
        {
            RuleFor(x => x.Year).InclusiveBetween(2000, 2100).WithMessage("El año no es válido.");
            RuleFor(x => x.WeekCode).NotEmpty().Length(2).WithMessage("La semana debe tener 2 dígitos.");
            RuleFor(x => x.TrabajadorCode).NotEmpty().WithMessage("Falta el trabajador.");
            RuleFor(x => x.Dias).NotEmpty().WithMessage("No hay días para grabar.")
                .Must(d => d.Count <= 31).WithMessage("Demasiados días para una semana.");

            RuleForEach(x => x.Dias).ChildRules(dia =>
            {
                dia.RuleFor(d => d.EntryMark).Must(Horas.EsValida).WithMessage("Hora de entrada no válida (HH:mm).");
                dia.RuleFor(d => d.ExitMark).Must(Horas.EsValida).WithMessage("Hora de salida no válida (HH:mm).");
                dia.RuleFor(d => d.EarlyEntryAuthorized).Must(Horas.EsValida).WithMessage("Hora de ingreso autorizado no válida (HH:mm).");
                dia.RuleFor(d => d.LateToleranceMinutes).InclusiveBetween(0, 720).WithMessage("La tolerancia debe estar entre 0 y 720 minutos.");
                dia.RuleFor(d => d.OvertimeDiscountMinutes).InclusiveBetween(0, 720).WithMessage("El descuento debe estar entre 0 y 720 minutos.");
                dia.RuleFor(d => d.MotivoDiaCode).MaximumLength(2).WithMessage("El motivo tiene 2 caracteres.");
            });
        }
    }
}
