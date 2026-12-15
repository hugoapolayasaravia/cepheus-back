using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.UpdateDetraccionVenta
{
    public class UpdateDetraccionVentaCommandValidator : AbstractValidator<UpdateDetraccionVentaCommand>
    {
        public UpdateDetraccionVentaCommandValidator()
        {
            RuleFor(x => x.Year).NotEmpty().Length(4);
            RuleFor(x => x.LotNumber).NotEmpty().Length(4);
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
