using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.EjecutarCorrida;

public sealed class EjecutarCorridaCommandValidator : AbstractValidator<EjecutarCorridaCommand>
{
    public EjecutarCorridaCommandValidator()
    {
        RuleFor(x => x.PlantaCode).NotEmpty().MaximumLength(2)
            .WithMessage("La planta es obligatoria.");

        RuleFor(x => x.PeriodCode)
            .Must(p => PlaniRules.IsValidPeriod(p))
            .When(x => !string.IsNullOrWhiteSpace(x.PeriodCode))
            .WithMessage("El período debe tener el formato AAAAMM (ej. 202605).");

        RuleFor(x => x.FiltroId).GreaterThan(0)
            .WithMessage("Debe indicar el filtro de la corrida.");

        RuleFor(x => x.Metodo).MaximumLength(50);

        RuleFor(x => x.FactorColchon)
            .InclusiveBetween(0m, 1000m)
            .When(x => x.FactorColchon.HasValue)
            .WithMessage("El factor de colchón debe estar entre 0 y 1000.");
    }
}
