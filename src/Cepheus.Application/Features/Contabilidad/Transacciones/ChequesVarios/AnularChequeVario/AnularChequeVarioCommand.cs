using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using FluentValidation;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.AnularChequeVario
{
    public record AnularChequeVarioCommand(string Code, bool AnularOperacion, bool AnularAsiento, bool LiberarCheque)
        : IRequest<ChequeVarioResponse>;

    public class AnularChequeVarioCommandValidator : AbstractValidator<AnularChequeVarioCommand>
    {
        public AnularChequeVarioCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        }
    }
}
