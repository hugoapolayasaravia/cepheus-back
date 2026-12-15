using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.MarcarImpresionChequeVario
{
    public record MarcarImpresionChequeVarioCommand(string Code) : IRequest<ChequeVarioResponse>;

    public class MarcarImpresionChequeVarioCommandValidator : AbstractValidator<MarcarImpresionChequeVarioCommand>
    {
        public MarcarImpresionChequeVarioCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        }
    }

    /// <summary>Legacy ue_set_btn_imp: registra la impresión del comprobante Caja y Bancos (impresion_che = 'S').</summary>
    public class MarcarImpresionChequeVarioCommandHandler
        : IRequestHandler<MarcarImpresionChequeVarioCommand, ChequeVarioResponse>
    {
        private readonly IUnitOfWork _uow;

        public MarcarImpresionChequeVarioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(
            MarcarImpresionChequeVarioCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            var cheque = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException("Codigo de Operacion no existe Verifique por favor ..");

            if ((cheque.AsientoCancelacionCode ?? string.Empty).Trim().Length != ChequeVarioRules.AsientoLength)
            {
                throw new InvalidOperationException("Asiento Contable no Generado...");
            }

            cheque.ComprobanteCajaBancosImpreso = true;
            await _uow.SaveChangesAsync(cancellationToken);
            _uow.ClearTracking();

            return (await ChequeVarioMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
