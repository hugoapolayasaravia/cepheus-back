using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.CreateChequeMixto
{
    public record CreateChequeMixtoCommand(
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

    public class CreateChequeMixtoCommandValidator : PagoProveedorCabeceraValidator<CreateChequeMixtoCommand>
    {
    }
}
