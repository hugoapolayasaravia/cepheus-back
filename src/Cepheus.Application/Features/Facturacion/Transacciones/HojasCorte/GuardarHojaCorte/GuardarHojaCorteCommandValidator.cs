using Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.Common;
using Cepheus.Domain.Facturacion.Transacciones;
using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.HojasCorte.GuardarHojaCorte;

public sealed class GuardarHojaCorteCommandValidator : AbstractValidator<GuardarHojaCorteCommand>
{
    private sealed class DetalleValidator : HojaCorteDetalleFieldsValidator<GuardarHojaCorteDetalleRequest>
    {
        public DetalleValidator()
        {
            RuleFor(x => x.ProductoTipoCode).NotEmpty()
                .Must(t => HojaCorteProductoTipos.IsValid(t?.Trim() ?? string.Empty))
                .WithMessage("ProductoTipoCode debe ser 16 (vigueta) o 18 (bovedilla).");

            RuleFor(x => x.ProductoCode).NotEmpty().MaximumLength(4)
                .WithMessage("El código de producto es obligatorio.");
        }
    }

    private sealed class DataValidator : HojaCorteHeaderValidator<GuardarHojaCorteRequest>
    {
        public DataValidator()
        {
            RuleFor(x => x.Date).NotEmpty().WithMessage("La fecha es obligatoria.");

            RuleFor(x => x.Detalles).NotEmpty()
                .WithMessage("Ingrese al menos una línea de detalle para la Hoja de Corte.");

            RuleForEach(x => x.Detalles).SetValidator(new DetalleValidator());
        }
    }

    public GuardarHojaCorteCommandValidator()
    {
        RuleFor(x => x.Year).NotEmpty().Length(4);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(8);
        RuleFor(x => x.Data).NotNull().SetValidator(new DataValidator());
    }
}
