using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.GenerarAsientoDocumentoCompra
{
    public class GenerarAsientoDocumentoCompraCommandValidator : AbstractValidator<GenerarAsientoDocumentoCompraCommand>
    {
        public GenerarAsientoDocumentoCompraCommandValidator()
        {
            RuleFor(x => x.ComprobantePagoCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.ProveedorCode).NotEmpty().MaximumLength(5);
            RuleFor(x => x.NumeroDocumento).NotEmpty().MaximumLength(20);
            RuleFor(x => x.Anio).NotEmpty().Matches(@"^\d{4}$").WithMessage("El año debe tener 4 dígitos.");
            RuleFor(x => x.Mes).NotEmpty().Matches(@"^(0?[1-9]|1[0-2])$").WithMessage("El mes debe estar entre 01 y 12.");
        }
    }
}
