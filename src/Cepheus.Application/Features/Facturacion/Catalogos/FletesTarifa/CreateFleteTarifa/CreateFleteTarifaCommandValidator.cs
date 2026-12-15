using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Facturacion.Catalogos;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Catalogos.FletesTarifa.CreateFleteTarifa
{
    public class CreateFleteTarifaCommandValidator : AbstractValidator<CreateFleteTarifaCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateFleteTarifaCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.FleteCode).NotEmpty().Length(2);
            RuleFor(x => x.PlantaCode).NotEmpty().Length(2);
            RuleFor(x => x.ProductoTipoCode).NotEmpty().MaximumLength(2);
            RuleFor(x => x.ProductoCode).NotEmpty().MaximumLength(4);
            RuleFor(x => x.TransportistaCode).MaximumLength(4);
            RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);

            RuleFor(x => x.FleteCode)
                .MustAsync(async (c, ct) => await _uow.Facturacion.Catalogos.Fletes.Query()
                    .AnyAsync(f => f.Code == c.Trim().ToUpper(), ct))
                .WithMessage("El flete indicado no existe.")
                .When(x => !string.IsNullOrWhiteSpace(x.FleteCode));

            RuleFor(x => x.PlantaCode)
                .MustAsync(async (c, ct) => await _uow.Comunes.Plantas.Query()
                    .AnyAsync(p => p.Code == c.Trim().ToUpper(), ct))
                .WithMessage("La planta indicada no existe.")
                .When(x => !string.IsNullOrWhiteSpace(x.PlantaCode));

            RuleFor(x => x)
                .MustAsync(NotExist)
                .WithMessage("Ya existe una tarifa para esa combinación de flete, planta, producto y transportista.");
        }

        private async Task<bool> NotExist(CreateFleteTarifaCommand c, CancellationToken cancellationToken)
        {
            var transportista = string.IsNullOrWhiteSpace(c.TransportistaCode)
                ? FleteTarifa.TransportistaGeneral
                : c.TransportistaCode.Trim();

            return !await _uow.Facturacion.Catalogos.FletesTarifa.Query()
                .AnyAsync(t =>
                    t.FleteCode == c.FleteCode &&
                    t.PlantaCode == c.PlantaCode &&
                    t.ProductoTipoCode == c.ProductoTipoCode &&
                    t.ProductoCode == c.ProductoCode &&
                    t.TransportistaCode == transportista, cancellationToken);
        }
    }
}
