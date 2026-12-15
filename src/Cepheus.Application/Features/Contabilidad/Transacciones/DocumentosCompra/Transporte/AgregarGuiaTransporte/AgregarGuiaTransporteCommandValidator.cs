using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.AgregarGuiaTransporte
{
    public class AgregarGuiaTransporteCommandValidator : AbstractValidator<AgregarGuiaTransporteCommand>
    {
        public AgregarGuiaTransporteCommandValidator()
        {
            RuleFor(x => x.ComprobantePagoCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.ProveedorCode).NotEmpty().MaximumLength(5);
            RuleFor(x => x.NumeroDocumento).NotEmpty().MaximumLength(15);
            RuleFor(x => x.GuiaNumber).NotEmpty().MaximumLength(10);
        }
    }
}
