using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.HorariosSubAreas.UpdateHorarioSubArea
{
    public class UpdateHorarioSubAreaCommandValidator : AbstractValidator<UpdateHorarioSubAreaCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateHorarioSubAreaCommandValidator(IUnitOfWork uow)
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

            RuleFor(x => x.HorarioCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Horario es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.Horarios.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Horario no existe.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Horario")
                .WithMessage("Ese horario ya está permitido para esa subárea.");
        }

        private async Task<bool> Unico(UpdateHorarioSubAreaCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.HorariosSubAreas.Query().AnyAsync(t =>
                t.SubAreaCode == c.SubAreaCode.Trim().ToUpper() && t.HorarioCode == c.HorarioCode.Trim().ToUpper() && t.Id != c.Id, ct);

    }
}
