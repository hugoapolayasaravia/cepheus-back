using FluentValidation;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Formulas.SetFormulaActiva;

public sealed class SetFormulaActivaCommandValidator : AbstractValidator<SetFormulaActivaCommand>
{
    public SetFormulaActivaCommandValidator()
    {
        RuleFor(x => x.ConceptoCode).NotEmpty().MaximumLength(3);
        RuleFor(x => x.OpcionCode).NotEmpty().Length(1);
    }
}
