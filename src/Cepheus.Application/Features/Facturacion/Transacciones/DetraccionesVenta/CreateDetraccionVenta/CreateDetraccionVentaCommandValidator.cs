using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.CreateDetraccionVenta
{
    public class CreateDetraccionVentaCommandValidator : AbstractValidator<CreateDetraccionVentaCommand>
    {
        public CreateDetraccionVentaCommandValidator()
        {
            RuleFor(x => x.Year).NotEmpty().Length(4).Matches("^[0-9]{4}$").WithMessage("El año debe tener 4 dígitos.");
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).NotEmpty()
                .GreaterThanOrEqualTo(x => x.StartDate).WithMessage("La fecha final no puede ser menor que la inicial.");
            RuleFor(x => x.Series1).MaximumLength(3);
            RuleFor(x => x.Series2).MaximumLength(3);
            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.Series1) || !string.IsNullOrWhiteSpace(x.Series2))
                .WithMessage("Indique al menos una serie de factura.");
        }
    }
}
