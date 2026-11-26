using FluentValidation;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.UnidadesHorometro.GetCalendarioUnidadesHorometro
{
    public class GetCalendarioUnidadesHorometroQueryValidator : AbstractValidator<GetCalendarioUnidadesHorometroQuery>
    {
        public const int MaxDias = 62;

        public GetCalendarioUnidadesHorometroQueryValidator()
        {
            RuleFor(x => x.FechaDesde).NotEmpty();
            RuleFor(x => x.FechaHasta)
                .NotEmpty()
                .GreaterThanOrEqualTo(x => x.FechaDesde).WithMessage("La fecha final no puede ser anterior a la inicial.");
            RuleFor(x => x)
                .Must(x => (x.FechaHasta.Date - x.FechaDesde.Date).TotalDays < MaxDias)
                .WithMessage($"El rango no puede superar {MaxDias} días.")
                .When(x => x.FechaHasta >= x.FechaDesde);
        }
    }
}
