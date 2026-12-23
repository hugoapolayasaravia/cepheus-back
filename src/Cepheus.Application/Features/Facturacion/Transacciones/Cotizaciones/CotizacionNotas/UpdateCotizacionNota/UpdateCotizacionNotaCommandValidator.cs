using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.UpdateCotizacionNota
{
    public class UpdateCotizacionNotaCommandValidator : AbstractValidator<UpdateCotizacionNotaCommand>
    {
        public UpdateCotizacionNotaCommandValidator()
        {
            RuleFor(x => x.NegocioCode).NotEmpty().Length(2);
            RuleFor(x => x.Year).NotEmpty().Length(4);
            RuleFor(x => x.Month).NotEmpty().Length(2);
            RuleFor(x => x.Code).NotEmpty().Length(8);
            RuleFor(x => x.Description).NotEmpty().WithMessage("La descripción de la nota es obligatoria.");
            RuleFor(x => x.Option).IsInEnum();
            RuleFor(x => x.RowVersion).NotEmpty();
        }
    }
}
