using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarDetraccionDocumentoCompra
{
    public class ActualizarDetraccionDocumentoCompraCommandValidator : AbstractValidator<ActualizarDetraccionDocumentoCompraCommand>
    {
        public ActualizarDetraccionDocumentoCompraCommandValidator()
        {
            RuleFor(x => x.ComprobantePagoCode).NotEmpty();
            RuleFor(x => x.ProveedorCode).NotEmpty();
            RuleFor(x => x.NumeroDocumento).NotEmpty();

            RuleFor(x => x)
                .Must(x => string.IsNullOrWhiteSpace(x.TipoBienCode) == string.IsNullOrWhiteSpace(x.TipoOperacionCode))
                .WithMessage("El tipo de bien y el tipo de operación deben indicarse juntos.")
                .OverridePropertyName("TipoBienCode");

            RuleFor(x => x.NumeroDetraccion).MaximumLength(10);
            RuleFor(x => x.MontoDetraccionSol).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FechaEmisionDetraccion)
                .Must(f => f!.Value.Date <= DateTime.Today)
                .WithMessage("La fecha de emisión de la detracción no puede ser mayor a la fecha actual.")
                .When(x => x.FechaEmisionDetraccion.HasValue);
        }
    }
}
