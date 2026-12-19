using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.RentaQuintaTramos.UpdateRentaQuintaTramo
{
    public class UpdateRentaQuintaTramoCommandValidator : AbstractValidator<UpdateRentaQuintaTramoCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateRentaQuintaTramoCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador es obligatorio.");
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

            RuleFor(x => x.Year)
                .InclusiveBetween(2000, 2100)
                .WithMessage("Año debe estar entre 2000 y 2100.");

            RuleFor(x => x.Sequence)
                .InclusiveBetween(1, 20)
                .WithMessage("Tramo (orden) debe estar entre 1 y 20.");

            RuleFor(x => x.FromUit)
                .InclusiveBetween(0, 9999)
                .WithMessage("Desde (UIT) debe estar entre 0 y 9999.");

            RuleFor(x => x.ToUit)
                .InclusiveBetween(0m, 9999m)
                .When(x => x.ToUit.HasValue)
                .WithMessage("Hasta (UIT) debe estar entre 0 y 9999.");

            RuleFor(x => x.Rate)
                .InclusiveBetween(0, 100)
                .WithMessage("Tasa (%) debe estar entre 0 y 100.");

            RuleFor(x => x.ToUit)
                .GreaterThan(x => x.FromUit)
                .When(x => x.ToUit.HasValue)
                .WithMessage("El límite superior debe ser mayor al inferior.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Tramo")
                .WithMessage("Ya existe ese número de tramo para ese año.");
        }

        private async Task<bool> Unico(UpdateRentaQuintaTramoCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.RentaQuintaTramos.Query().AnyAsync(t =>
                t.Year == c.Year && t.Sequence == c.Sequence && t.Id != c.Id, ct);

    }
}
