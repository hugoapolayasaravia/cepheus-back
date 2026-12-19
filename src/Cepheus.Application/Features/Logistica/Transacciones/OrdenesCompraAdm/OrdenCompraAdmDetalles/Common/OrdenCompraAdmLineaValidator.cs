// Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdministracion.OrdenCompraAdministracionDetalles/Common/OrdenCompraAdministracionLineaValidator.cs
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.OrdenCompraAdmDetalles.Common
{
    public abstract class OrdenCompraAdmLineaValidator<T> : AbstractValidator<T>
        where T : IOrdenCompraAdmLinea
    {
        protected OrdenCompraAdmLineaValidator(IUnitOfWork uow)
        {
            RuleFor(x => x.Glosa)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.UnidadMedidaCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustAsync(async (c, ct) =>
                    await uow.Logistica.Catalogos.UnidadesMedida.Query()
                        .AnyAsync(u => u.Code == c.Trim().ToUpper(), ct))
                .WithMessage("La unidad de medida indicada no existe.");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0)
                .WithMessage("La cantidad debe ser mayor a 0.");

            RuleFor(x => x.Precio)
                .GreaterThan(0)
                .WithMessage("El precio debe ser mayor a 0.");

            // El descuento es un porcentaje (legacy: dscto_art decimal(5), wDto = cant × precio × dto / 100).
            RuleFor(x => x.Descuento)
                .InclusiveBetween(0, 100)
                .WithMessage("El descuento es un porcentaje entre 0 y 100.");

            RuleFor(x => x)
                .Must(l => OrdenCompraAdmTotalsCalculator.CalculateLineTotal(l.Cantidad, l.Precio, l.Descuento) > 0)
                .When(l => l.Cantidad > 0 && l.Precio > 0 && l.Descuento >= 0 && l.Descuento <= 100)
                .WithMessage("El total de la línea debe ser mayor a 0.");

            RuleFor(x => x.SubCentroCostoCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MustAsync(async (c, ct) =>
                    await uow.Logistica.Maestros.SubCentrosCosto.Query()
                        .AnyAsync(s => s.Code == c.Trim().ToUpper(), ct))
                .WithMessage("El subcentro de costo indicado no existe.");
        }
    }
}
