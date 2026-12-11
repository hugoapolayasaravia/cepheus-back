using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarReferenciaDocumentoCompra
{
    public class ActualizarReferenciaDocumentoCompraCommandValidator : AbstractValidator<ActualizarReferenciaDocumentoCompraCommand>
    {
        public ActualizarReferenciaDocumentoCompraCommandValidator()
        {
            RuleFor(x => x.ComprobantePagoCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.ProveedorCode).NotEmpty().MaximumLength(5);
            RuleFor(x => x.NumeroDocumento).NotEmpty().MaximumLength(20);
            RuleFor(x => x.DocumentoOrigenComprobantePagoCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.DocumentoOrigenNumero).NotEmpty().MaximumLength(20);
        }
    }
}
