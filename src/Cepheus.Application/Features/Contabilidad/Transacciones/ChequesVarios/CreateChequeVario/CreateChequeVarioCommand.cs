using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.CreateChequeVario
{
    public record CreateChequeVarioCommand(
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

    public class CreateChequeVarioCommandValidator : ChequeVarioCabeceraValidator<CreateChequeVarioCommand>
    {
    }
}
