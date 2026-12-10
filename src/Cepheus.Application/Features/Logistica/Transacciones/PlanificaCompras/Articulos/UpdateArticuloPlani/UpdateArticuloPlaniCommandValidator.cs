using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Articulos.UpdateArticuloPlani;

public sealed class UpdateArticuloPlaniCommandValidator : AbstractValidator<UpdateArticuloPlaniCommand>
{
    public UpdateArticuloPlaniCommandValidator()
    {
        RuleFor(x => x.PlantaCode).NotEmpty().MaximumLength(2);
        RuleFor(x => x.ArticuloCode).NotEmpty().MaximumLength(7);
        RuleFor(x => x.StockMinimo).GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");
        RuleFor(x => x.StockMaximo).GreaterThanOrEqualTo(0).WithMessage("El stock máximo no puede ser negativo.");
        RuleFor(x => x).Must(x => x.StockMaximo == 0 || x.StockMaximo >= x.StockMinimo)
            .WithMessage("El stock máximo no puede ser menor que el mínimo.");
        RuleFor(x => x.StockSeguridad).GreaterThanOrEqualTo(0).WithMessage("El stock de seguridad no puede ser negativo.");
        RuleFor(x => x.LoteCompra).GreaterThanOrEqualTo(0).WithMessage("El lote no puede ser negativo.");
        RuleFor(x => x.MultiploCompra).GreaterThanOrEqualTo(0).WithMessage("El múltiplo no puede ser negativo.");
    }
}
