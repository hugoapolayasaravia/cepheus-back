using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.UpdateCotizacionAccion
{
    public class UpdateCotizacionAccionCommandValidator : AbstractValidator<UpdateCotizacionAccionCommand>
    {
        public UpdateCotizacionAccionCommandValidator()
        {
            RuleFor(x => x.NegocioCode).NotEmpty().Length(2);
            RuleFor(x => x.Year).NotEmpty().Length(4);
            RuleFor(x => x.Month).NotEmpty().Length(2);
            RuleFor(x => x.Code).NotEmpty().Length(8);
            RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción de la acción es obligatoria.");
            RuleFor(x => x.Status).IsInEnum();
            RuleFor(x => x.RowVersion).NotEmpty();
        }
    }
}
