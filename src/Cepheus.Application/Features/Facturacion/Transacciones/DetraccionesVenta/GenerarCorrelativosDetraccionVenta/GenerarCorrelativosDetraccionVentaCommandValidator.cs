using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GenerarCorrelativosDetraccionVenta
{
    public class GenerarCorrelativosDetraccionVentaCommandValidator : AbstractValidator<GenerarCorrelativosDetraccionVentaCommand>
    {
        public GenerarCorrelativosDetraccionVentaCommandValidator()
        {
            RuleFor(x => x.Year).NotEmpty().Length(4);
            RuleFor(x => x.LotNumber).NotEmpty().Length(4);
            RuleFor(x => x.PaymentDate).NotEmpty();
            RuleFor(x => x.FirstDocument).NotEmpty().MaximumLength(10).Matches("^[0-9]+$")
                .WithMessage("El primer documento debe ser numérico (hasta 10 dígitos).");
        }
    }
}
