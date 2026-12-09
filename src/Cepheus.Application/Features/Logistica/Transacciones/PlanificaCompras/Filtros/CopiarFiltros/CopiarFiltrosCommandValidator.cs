using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CopiarFiltros;

public sealed class CopiarFiltrosCommandValidator : AbstractValidator<CopiarFiltrosCommand>
{
    public CopiarFiltrosCommandValidator()
    {
        RuleFor(x => x.PlantaOrigenCode).NotEmpty().MaximumLength(2);
        RuleFor(x => x.PlantaDestinoCode).NotEmpty().MaximumLength(2);
        RuleFor(x => x)
            .Must(x => PlaniRules.NormalizePlanta(x.PlantaOrigenCode) != PlaniRules.NormalizePlanta(x.PlantaDestinoCode))
            .WithMessage("La planta origen y destino no pueden ser la misma.");
    }
}
