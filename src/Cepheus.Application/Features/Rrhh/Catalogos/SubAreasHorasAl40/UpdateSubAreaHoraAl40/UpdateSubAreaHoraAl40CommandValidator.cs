using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.SubAreasHorasAl40.UpdateSubAreaHoraAl40
{
    public class UpdateSubAreaHoraAl40CommandValidator : AbstractValidator<UpdateSubAreaHoraAl40Command>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSubAreaHoraAl40CommandValidator(IUnitOfWork uow)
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

            RuleFor(x => x.StartTime)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Desde (HH:mm) es obligatorio.")
                .MaximumLength(5).WithMessage("Desde (HH:mm) no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Desde debe tener el formato HH:mm (ejemplo 06:00).");

            RuleFor(x => x.EndTime)
                .MaximumLength(5).WithMessage("Hasta (HH:mm) no puede exceder los 5 caracteres.")
                .Matches(@"^([01][0-9]|2[0-3]):[0-5][0-9]$").WithMessage("Hasta debe tener el formato HH:mm (ejemplo 23:55).")
                .When(x => !string.IsNullOrWhiteSpace(x.EndTime));

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unica(c, ct))
                .WithName("Subárea")
                .WithMessage("Esa subárea ya tiene su franja de horas al 40 %.");
        }

        private async Task<bool> Unica(UpdateSubAreaHoraAl40Command c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.SubAreasHorasAl40.Query().AnyAsync(t =>
                t.SubAreaCode == c.SubAreaCode.Trim().ToUpper() && t.Id != c.Id, ct);

    }
}
