using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Catalogos.ConceptosTiposTrabajador.UpdateConceptoTipoTrabajador
{
    public class UpdateConceptoTipoTrabajadorCommandValidator : AbstractValidator<UpdateConceptoTipoTrabajadorCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateConceptoTipoTrabajadorCommandValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador es obligatorio.");
            RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion es obligatorio para control de concurrencia.");

            RuleFor(x => x.TipoTrabajadorCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Tipo de trabajador es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.TiposTrabajador.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Tipo de trabajador no existe.");

            RuleFor(x => x.ConceptoCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Concepto es obligatorio.")
                .MustAsync(async (code, ct) => await _uow.Rrhh.Catalogos.Conceptos.Query()
                    .AnyAsync(a => a.Code == code.Trim().ToUpper(), ct))
                .WithMessage("Concepto no existe.");

            RuleFor(x => x.AccountCode)
                .MaximumLength(20).WithMessage("Cuenta contable no puede exceder los 20 caracteres.")
                .When(x => !string.IsNullOrWhiteSpace(x.AccountCode));

            RuleFor(x => x.AnnexCode)
                .MaximumLength(10).WithMessage("Anexo contable no puede exceder los 10 caracteres.")
                .When(x => !string.IsNullOrWhiteSpace(x.AnnexCode));

            RuleFor(x => x.SortOrder)
                .InclusiveBetween(0, 9999)
                .WithMessage("Orden debe estar entre 0 y 9999.");

            RuleFor(x => x.SecondarySortOrder)
                .InclusiveBetween(0, 9999)
                .WithMessage("Orden secundario debe estar entre 0 y 9999.");

            RuleFor(x => x)
                .MustAsync(async (c, ct) => await Unico(c, ct))
                .WithName("Concepto")
                .WithMessage("Ese concepto ya está registrado para ese tipo de trabajador.");
        }

        private async Task<bool> Unico(UpdateConceptoTipoTrabajadorCommand c, CancellationToken ct)
            => !await _uow.Rrhh.Catalogos.ConceptosTiposTrabajador.Query().AnyAsync(t =>
                t.TipoTrabajadorCode == c.TipoTrabajadorCode.Trim().ToUpper()
                && t.ConceptoCode == c.ConceptoCode.Trim().ToUpper() && t.Id != c.Id, ct);

    }
}
