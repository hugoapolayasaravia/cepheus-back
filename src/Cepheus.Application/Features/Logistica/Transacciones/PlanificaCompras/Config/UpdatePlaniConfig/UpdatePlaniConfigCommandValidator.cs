using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Config.UpdatePlaniConfig;

public sealed class UpdatePlaniConfigCommandValidator : AbstractValidator<UpdatePlaniConfigCommand>
{
    public UpdatePlaniConfigCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Valor).NotEmpty().MaximumLength(100).WithMessage("El valor es obligatorio (máx. 100).");
    }
}
