using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.AddDetraccionVentaDocumento
{
    public class AddDetraccionVentaDocumentoCommandValidator : AbstractValidator<AddDetraccionVentaDocumentoCommand>
    {
        public AddDetraccionVentaDocumentoCommandValidator()
        {
            RuleFor(x => x.Year).NotEmpty().Length(4);
            RuleFor(x => x.LotNumber).NotEmpty().Length(4);
            RuleFor(x => x.DocumentNumber).NotEmpty().MaximumLength(10);
            RuleFor(x => x.Amount).GreaterThan(0m).When(x => x.Amount.HasValue)
                .WithMessage("El importe de la detracción debe ser mayor a cero.");
        }
    }
}
