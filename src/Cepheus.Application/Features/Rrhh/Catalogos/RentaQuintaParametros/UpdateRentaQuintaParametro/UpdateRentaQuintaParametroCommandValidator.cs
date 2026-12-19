using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaParametros.UpdateRentaQuintaParametro
{
    public class UpdateRentaQuintaParametroCommandValidator : AbstractValidator<UpdateRentaQuintaParametroCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateRentaQuintaParametroCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador es obligatorio.");
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

            RuleFor(x => x.Year)
                .InclusiveBetween(2000, 2100)
                .WithMessage("Año debe estar entre 2000 y 2100.");

            RuleFor(x => x.TipoPlanillaCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Tipo de planilla es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.TiposPlanilla.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Tipo de planilla no existe.");

            RuleFor(x => x.UitAmount)
                .InclusiveBetween(0, 999999)
                .WithMessage("Valor de la UIT debe estar entre 0 y 999999.");

            RuleFor(x => x.PeriodsPerYear)
                .InclusiveBetween(1, 366)
                .WithMessage("Periodos por año debe estar entre 1 y 366.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Año")
                .WithMessage("Ya existe un parámetro para ese año y tipo de planilla.");
        }

        private async Task<bool> Unico(UpdateRentaQuintaParametroCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.RentaQuintaParametros.Query().AnyAsync(t =>
                t.Year == c.Year && t.TipoPlanillaCode == c.TipoPlanillaCode.Trim().ToUpper() && t.Id != c.Id, ct);

    }
}
