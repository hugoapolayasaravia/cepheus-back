using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Filtros.CreateFiltro;

public sealed class CreateFiltroCommandValidator : AbstractValidator<CreateFiltroCommand>
{
    public CreateFiltroCommandValidator()
    {
        RuleFor(x => x.PlantaCode).NotEmpty().MaximumLength(2).WithMessage("La planta es obligatoria.");
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100).WithMessage("El nombre del filtro es obligatorio (máx. 100).");
        RuleFor(x => x.Metodo).MaximumLength(50);
        RuleFor(x => x.Abc).MaximumLength(10);
        RuleFor(x => x.Familia).MaximumLength(200);
        RuleFor(x => x.SubFamilia).MaximumLength(500);
        RuleFor(x => x.Proveedor).MaximumLength(200);
        RuleFor(x => x.FamiliaExcluir).MaximumLength(200);
        RuleFor(x => x.SubFamiliaExcluir).MaximumLength(500);
        RuleFor(x => x.ArticuloDesde).MaximumLength(7);
        RuleFor(x => x.ArticuloHasta).MaximumLength(7);
    }
}
