using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosDias.UpdateHorarioDia
{
    public class UpdateHorarioDiaCommandValidator : AbstractValidator<UpdateHorarioDiaCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateHorarioDiaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador es obligatorio.");
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

            RuleFor(x => x.HorarioCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Horario es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.Horarios.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Horario no existe.");

            RuleFor(x => x.WeekDay)
                .InclusiveBetween(1, 7)
                .WithMessage("Día (1=domingo ... 7=sábado) debe estar entre 1 y 7.");

            RuleFor(x => x.EntryTime)
                .MaximumLength(5).WithMessage("Entrada no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Entrada debe tener el formato HH:mm (ejemplo 07:30).")
                .When(x => !string.IsNullOrWhiteSpace(x.EntryTime));

            RuleFor(x => x.ExitTime)
                .MaximumLength(5).WithMessage("Salida no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Salida debe tener el formato HH:mm (ejemplo 07:30).")
                .When(x => !string.IsNullOrWhiteSpace(x.ExitTime));

            RuleFor(x => x.LunchStart)
                .MaximumLength(5).WithMessage("Inicio de almuerzo no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Inicio de almuerzo debe tener el formato HH:mm (ejemplo 07:30).")
                .When(x => !string.IsNullOrWhiteSpace(x.LunchStart));

            RuleFor(x => x.LunchEnd)
                .MaximumLength(5).WithMessage("Fin de almuerzo no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Fin de almuerzo debe tener el formato HH:mm (ejemplo 07:30).")
                .When(x => !string.IsNullOrWhiteSpace(x.LunchEnd));

            RuleFor(x => x.DinnerStart)
                .MaximumLength(5).WithMessage("Inicio de cena no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Inicio de cena debe tener el formato HH:mm (ejemplo 07:30).")
                .When(x => !string.IsNullOrWhiteSpace(x.DinnerStart));

            RuleFor(x => x.DinnerEnd)
                .MaximumLength(5).WithMessage("Fin de cena no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Fin de cena debe tener el formato HH:mm (ejemplo 07:30).")
                .When(x => !string.IsNullOrWhiteSpace(x.DinnerEnd));

            RuleFor(x => x.ToleranceMinutes)
                .InclusiveBetween(0, 240)
                .WithMessage("Tolerancia de ingreso (minutos) debe estar entre 0 y 240.");

            RuleFor(x => x)
                .Must(c => string.IsNullOrWhiteSpace(c.EntryTime) == string.IsNullOrWhiteSpace(c.ExitTime))
                .WithName("Entrada y salida")
                .WithMessage("Indica la entrada y la salida, o deja ambas vacías.");

            RuleFor(x => x)
                .Must(c => string.IsNullOrWhiteSpace(c.LunchStart) == string.IsNullOrWhiteSpace(c.LunchEnd))
                .WithName("Almuerzo")
                .WithMessage("Indica el inicio y el fin del almuerzo, o deja ambos vacíos.");

            RuleFor(x => x)
                .Must(c => string.IsNullOrWhiteSpace(c.DinnerStart) == string.IsNullOrWhiteSpace(c.DinnerEnd))
                .WithName("Cena")
                .WithMessage("Indica el inicio y el fin de la cena, o deja ambos vacíos.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Día")
                .WithMessage("Ese día ya está registrado para ese horario.");
        }

        private async Task<bool> Unico(UpdateHorarioDiaCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.HorariosDias.Query().AnyAsync(t =>
                t.HorarioCode == c.HorarioCode.Trim().ToUpper() && t.WeekDay == c.WeekDay && t.Id != c.Id, ct);

    }
}
