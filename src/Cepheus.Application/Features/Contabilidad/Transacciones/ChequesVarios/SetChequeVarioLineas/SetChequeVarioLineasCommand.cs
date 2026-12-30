using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using FluentValidation;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.SetChequeVarioLineas
{
    public record ChequeVarioLineaInput(
        string CuentaContableCode,
        string? AnexoCode,
        string? Descripcion,
        DateTime Fecha,
        decimal MontoSol,
        decimal MontoDol,
        string? ComprobantePagoCode,
        string? NumeroDocumento,
        string? ProveedorCode,
        string? CajaChicaCode);

    /// <summary>Reemplaza las líneas del cheque (legacy w_com_reg_det_cheques_varios + ue_eli_lin_det).</summary>
    public record SetChequeVarioLineasCommand(string Code, List<ChequeVarioLineaInput> Lineas)
        : IRequest<ChequeVarioResponse>;

    public class SetChequeVarioLineasCommandValidator : AbstractValidator<SetChequeVarioLineasCommand>
    {
        public SetChequeVarioLineasCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
            RuleFor(x => x.Lineas).NotNull();
            RuleForEach(x => x.Lineas).ChildRules(l =>
            {
                l.RuleFor(i => i.CuentaContableCode).NotEmpty().WithMessage("Solo Cuentas Especificas ....")
                    .Length(8).WithMessage("Solo Cuentas Especificas ....");
                l.RuleFor(i => i.Descripcion).MaximumLength(100)
                    .WithMessage("La descripción no puede exceder los 100 caracteres.");
                l.RuleFor(i => i.MontoSol).GreaterThanOrEqualTo(0).WithMessage("El monto no puede ser negativo.");
                l.RuleFor(i => i.MontoDol).GreaterThanOrEqualTo(0).WithMessage("El monto en dólares no puede ser negativo.");
                l.RuleFor(i => i).Must(i => i.MontoSol > 0 || i.MontoDol > 0).WithMessage("El monto debe ser mayor a cero.");
                l.RuleFor(i => i.ComprobantePagoCode).MaximumLength(2);
                l.RuleFor(i => i.NumeroDocumento).MaximumLength(15);
                l.RuleFor(i => i.AnexoCode).MaximumLength(5);
                l.RuleFor(i => i.ProveedorCode).MaximumLength(5);
                l.RuleFor(i => i.CajaChicaCode).MaximumLength(5);
            });
        }
    }
}
