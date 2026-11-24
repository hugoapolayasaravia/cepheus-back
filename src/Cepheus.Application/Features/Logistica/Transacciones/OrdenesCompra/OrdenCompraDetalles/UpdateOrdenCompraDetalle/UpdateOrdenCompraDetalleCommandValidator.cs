// Cepheus.Application/Features/Logistica/Transacciones/OrdenCompraDetalles/UpdateOrdenCompraDetalle/UpdateOrdenCompraDetalleCommandValidator.cs
using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenCompraDetalles.UpdateOrdenCompraDetalle
{
    public class UpdateOrdenCompraDetalleCommandValidator : AbstractValidator<UpdateOrdenCompraDetalleCommand>
    {
        public UpdateOrdenCompraDetalleCommandValidator()
        {
            RuleFor(x => x.CantidadArticulo).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
            RuleFor(x => x.PrecioArticulo).GreaterThan(0).WithMessage("El precio debe ser mayor a cero.");
            RuleFor(x => x.DescuentoArticulo).GreaterThanOrEqualTo(0).WithMessage("El descuento no puede ser negativo.");
            RuleFor(x => x)
                .Must(x => x.DescuentoArticulo < x.CantidadArticulo * x.PrecioArticulo)
                .WithMessage("El descuento no puede ser mayor o igual al importe de la línea.");
        }
    }
}
