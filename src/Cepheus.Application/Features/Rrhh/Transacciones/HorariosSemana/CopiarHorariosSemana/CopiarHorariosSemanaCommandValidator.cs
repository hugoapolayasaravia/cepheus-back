using FluentValidation;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.CopiarHorariosSemana
{
    public class CopiarHorariosSemanaCommandValidator : AbstractValidator<CopiarHorariosSemanaCommand>
    {
        public CopiarHorariosSemanaCommandValidator()
        {
            RuleFor(x => x.FromYear).InclusiveBetween(2000, 2100).WithMessage("El año de origen no es válido.");
            RuleFor(x => x.ToYear).InclusiveBetween(2000, 2100).WithMessage("El año de destino no es válido.");
            RuleFor(x => x.FromWeekCode).NotEmpty().Length(2).WithMessage("La semana de origen debe tener 2 dígitos.");
            RuleFor(x => x.ToWeekCode).NotEmpty().Length(2).WithMessage("La semana de destino debe tener 2 dígitos.");
            RuleFor(x => x)
                .Must(c => !(c.FromYear == c.ToYear && c.FromWeekCode.Trim() == c.ToWeekCode.Trim()))
                .WithName("Semana")
                .WithMessage("La semana de origen y la de destino deben ser distintas.");
        }
    }
}
