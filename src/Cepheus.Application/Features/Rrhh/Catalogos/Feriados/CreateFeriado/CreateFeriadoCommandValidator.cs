using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.Feriados.CreateFeriado
{
    public class CreateFeriadoCommandValidator : AbstractValidator<CreateFeriadoCommand>
    {
        private readonly IUnitOfWork _uow;

        public CreateFeriadoCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Descripción no puede exceder los 100 caracteres.")
                .When(x => !string.IsNullOrWhiteSpace(x.Name));

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Fecha")
                .WithMessage("Esa fecha ya está registrada como feriado.");
        }

        private async Task<bool> Unico(CreateFeriadoCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.Feriados.Query().AnyAsync(t => t.Date == c.Date.Date && t.Id != 0, ct);

    }
}
