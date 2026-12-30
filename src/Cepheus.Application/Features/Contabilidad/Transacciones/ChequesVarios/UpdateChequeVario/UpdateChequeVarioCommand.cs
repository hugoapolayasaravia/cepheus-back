using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using FluentValidation;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.UpdateChequeVario
{
    public record UpdateChequeVarioCommand(
        string Code,
        DateTime FechaEmision,
        string MonedaCode,
        string BancoCode,
        string CuentaBancariaNumero,
        string? NumeroCheque,
        string NumeroControl,
        string PlantaCode,
        string? PagarA,
        string? Glosa
    ) : IRequest<ChequeVarioResponse>, IChequeVarioCabecera;

    public class UpdateChequeVarioCommandValidator : ChequeVarioCabeceraValidator<UpdateChequeVarioCommand>
    {
        public UpdateChequeVarioCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().WithMessage("El código de operación es obligatorio.")
                .MaximumLength(10).WithMessage("El código de operación no puede exceder los 10 caracteres.");
        }
    }
}
