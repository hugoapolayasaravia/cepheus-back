using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.CrearArticulos
{
    public class CrearArticulosPedidoCommandValidator : AbstractValidator<CrearArticulosPedidoCommand>
    {
        public const int MaxLineas = 100;

        public CrearArticulosPedidoCommandValidator()
        {
            RuleFor(x => x.PlantaCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.PedidoCode).NotEmpty().MaximumLength(8);

            RuleFor(x => x.Lineas)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("No hay líneas para crear artículos.")
                .Must(l => l.Count <= MaxLineas).WithMessage($"Demasiadas líneas en una sola operación (máximo {MaxLineas}).")
                .Must(l => l.Select(x => x.ItemNumber).Distinct().Count() == l.Count).WithMessage("Hay líneas repetidas.");

            RuleForEach(x => x.Lineas).ChildRules(l =>
            {
                l.RuleFor(i => i.ItemNumber).GreaterThan(0);
                l.RuleFor(i => i.Name)
                    .NotEmpty().WithMessage("La descripción del artículo es obligatoria.")
                    .MaximumLength(80).WithMessage("La descripción del artículo no puede exceder los 80 caracteres.");
            });
        }
    }
}
