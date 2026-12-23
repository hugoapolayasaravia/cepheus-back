using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.CreateCotizacionAccion
{
    public class CreateCotizacionAccionCommandValidator : AbstractValidator<CreateCotizacionAccionCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateCotizacionAccionCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.NegocioCode).NotEmpty().Length(2);
            RuleFor(x => x.Year).NotEmpty().Length(4);
            RuleFor(x => x.Month).NotEmpty().Length(2);
            RuleFor(x => x.Code).NotEmpty().Length(8);
            RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción de la acción es obligatoria.");
            RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await _uow.Facturacion.Transacciones.Cotizaciones.Query()
                    .AnyAsync(q => q.NegocioCode == c.NegocioCode.Trim().ToUpper() && q.Year == c.Year
                                && q.Month == c.Month && q.Code == c.Code.Trim().ToUpper(), ct))
                .WithMessage("La cotización indicada no existe.");
        }
    }
}
