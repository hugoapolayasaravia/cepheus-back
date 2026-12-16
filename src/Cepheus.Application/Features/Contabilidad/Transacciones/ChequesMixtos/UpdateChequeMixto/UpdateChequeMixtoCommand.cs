using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using FluentValidation;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.UpdateChequeMixto
{
    public record UpdateChequeMixtoCommand(
        string Code,
        string ProveedorCode,
        DateTime FechaEmision,
        string BancoCode,
        string CuentaBancariaNumero,
        string? NumeroCheque,
        string NumeroControl,
        string PlantaCode,
        string? PagarA,
        string? Glosa,
        string FormaPagoCancelacionCode,
        int? ProveedorCuentaId,
        bool Canje = false,
        bool DepositoElectronico = false,
        string? ClienteCode = null
    ) : IRequest<ChequeMixtoResponse>, IPagoProveedorCabecera;

    public class UpdateChequeMixtoCommandValidator : PagoProveedorCabeceraValidator<UpdateChequeMixtoCommand>
    {
        public UpdateChequeMixtoCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().WithMessage("El código de operación es obligatorio.")
                .MaximumLength(10).WithMessage("El código de operación no puede exceder los 10 caracteres.");
        }
    }
}
