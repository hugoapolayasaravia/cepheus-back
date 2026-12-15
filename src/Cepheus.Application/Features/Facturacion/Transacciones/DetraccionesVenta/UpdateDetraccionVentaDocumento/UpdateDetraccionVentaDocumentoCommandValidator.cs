using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.UpdateDetraccionVentaDocumento
{
    public class UpdateDetraccionVentaDocumentoCommandValidator : AbstractValidator<UpdateDetraccionVentaDocumentoCommand>
    {
        public UpdateDetraccionVentaDocumentoCommandValidator()
        {
            RuleFor(x => x.Year).NotEmpty().Length(4);
            RuleFor(x => x.LotNumber).NotEmpty().Length(4);
            RuleFor(x => x.Line).GreaterThan(0);
            RuleFor(x => x.Amount).GreaterThan(0m).WithMessage("El importe de la detracción debe ser mayor a cero.");
        }
    }
}
