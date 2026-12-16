using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using FluentValidation;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.CreateChequeCliente
{
    /// <summary>
    /// Legacy w_com_reg_cheques_clientes: el cheque se registra a nombre de un cliente; el proveedor es el que tiene su
    /// mismo RUC (ProveedorCode).
    /// </summary>
    public record CreateChequeClienteCommand(
        string ClienteCode,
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
        bool DepositoElectronico = false
    ) : IRequest<ChequeMixtoResponse>, IPagoProveedorCabecera;

    public class CreateChequeClienteCommandValidator : PagoProveedorCabeceraValidator<CreateChequeClienteCommand>
    {
        public CreateChequeClienteCommandValidator()
        {
            RuleFor(x => x.ClienteCode).NotEmpty().WithMessage("Cliente no seleccionado.")
                .MaximumLength(5).WithMessage("El código del cliente no puede exceder los 5 caracteres.");
        }
    }
}
