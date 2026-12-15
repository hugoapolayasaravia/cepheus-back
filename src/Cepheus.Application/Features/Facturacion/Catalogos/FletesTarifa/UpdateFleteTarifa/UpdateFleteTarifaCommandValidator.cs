using FluentValidation;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.UpdateFleteTarifa
{
    public class UpdateFleteTarifaCommandValidator : AbstractValidator<UpdateFleteTarifaCommand>
    {
        public UpdateFleteTarifaCommandValidator()
        {
            RuleFor(x => x.FleteCode).NotEmpty().Length(2);
            RuleFor(x => x.PlantaCode).NotEmpty().Length(2);
            RuleFor(x => x.ProductoTipoCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.ProductoCode).NotEmpty().MaximumLength(4);
            RuleFor(x => x.TransportistaCode).NotEmpty().MaximumLength(4);
            RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.RowVersion)
                .NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");
        }
    }
}
