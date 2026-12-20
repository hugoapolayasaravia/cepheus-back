using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasRefrigerios.UpdateSubAreaRefrigerio
{
    public class UpdateSubAreaRefrigerioCommandValidator : AbstractValidator<UpdateSubAreaRefrigerioCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSubAreaRefrigerioCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador es obligatorio.");
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

            RuleFor(x => x.SubAreaCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Subárea es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.SubAreas.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Subárea no existe.");

            RuleFor(x => x.TipoTrabajadorCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Tipo de trabajador es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.TiposTrabajador.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Tipo de trabajador no existe.");

            RuleFor(x => x.LunchMinutes)
                .InclusiveBetween(0, 240)
                .WithMessage("Minutos de refrigerio debe estar entre 0 y 240.");

            RuleFor(x => x.DinnerMinutes)
                .InclusiveBetween(0, 240)
                .WithMessage("Minutos de cena debe estar entre 0 y 240.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Subárea")
                .WithMessage("Ya existe una regla de refrigerio para esa subárea y tipo de trabajador.");
        }

        private async Task<bool> Unico(UpdateSubAreaRefrigerioCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.SubAreasRefrigerios.Query().AnyAsync(t =>
                t.SubAreaCode == c.SubAreaCode.Trim().ToUpper() && t.TipoTrabajadorCode == c.TipoTrabajadorCode.Trim().ToUpper() && t.Id != c.Id, ct);

    }
}
