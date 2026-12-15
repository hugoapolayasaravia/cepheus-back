using FluentValidation;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.GenerarAsientoMultiple
{
    public class GenerarAsientoMultipleCommandValidator : AbstractValidator<GenerarAsientoMultipleCommand>
    {
        public GenerarAsientoMultipleCommandValidator()
        {
            RuleFor(x => x.Anio).NotEmpty().Length(4).Matches("^[0-9]{4}$");
            RuleFor(x => x.Mes).NotEmpty().Matches("^(0?[1-9]|1[0-2])$").WithMessage("Mes inválido (1 a 12).");
            RuleFor(x => x.Documentos).NotEmpty().WithMessage("no se registran documentos para la generación ...");
            RuleForEach(x => x.Documentos).ChildRules(d =>
            {
                d.RuleFor(x => x.ComprobantePagoCode).NotEmpty().MaximumLength(2);
                d.RuleFor(x => x.ProveedorCode).NotEmpty().MaximumLength(5);
                d.RuleFor(x => x.NumeroDocumento).NotEmpty().MaximumLength(15);
            });
        }
    }
}
