using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GenerarPedido;

public sealed class GenerarPedidoCommandValidator : AbstractValidator<GenerarPedidoCommand>
{
    public GenerarPedidoCommandValidator()
    {
        RuleFor(x => x.PlantaCode).NotEmpty().MaximumLength(2).WithMessage("La planta es obligatoria.");
        RuleFor(x => x.PeriodCode).NotEmpty().Length(6).WithMessage("El período es obligatorio (AAAAMM).");
        RuleFor(x => x.NumeroProceso).NotEmpty().MaximumLength(4).WithMessage("El número de proceso es obligatorio.");
        RuleFor(x => x.TipoPedidoCode).NotEmpty().WithMessage("El tipo de pedido es obligatorio.");
        RuleFor(x => x.TipoValeCode).NotEmpty().WithMessage("Pedido por es obligatorio.");
        RuleFor(x => x.TramiteCode).NotEmpty().WithMessage("El trámite es obligatorio.");
        RuleFor(x => x.SubCentroCostoCode).NotEmpty().WithMessage("El subcentro de costo es obligatorio.");
        RuleFor(x => x.TrabajadorCode).NotEmpty().WithMessage("El solicitante es obligatorio.");
        RuleFor(x => x.UnidadNegocioCode).NotEmpty().WithMessage("La unidad de negocio es obligatoria.");
        RuleFor(x => x.Observaciones).MaximumLength(500);
        RuleFor(x => x.Lineas).NotEmpty().WithMessage("Elija al menos una sugerencia.");
        RuleForEach(x => x.Lineas).ChildRules(l =>
            l.RuleFor(y => y.Cantidad).GreaterThan(0).When(y => y.Cantidad.HasValue)
                .WithMessage("La cantidad debe ser mayor a 0."));
    }
}
