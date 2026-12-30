using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.CreateChequeVario
{
    /// <summary>Legacy ue_set_btn_agr_var + ue_set_btn_grb_data: crea el cheque Pendiente; las líneas se cargan después.</summary>
    public class CreateChequeVarioCommandHandler : IRequestHandler<CreateChequeVarioCommand, ChequeVarioResponse>
    {
        private const int MaxAttempts = 3;
        private readonly IUnitOfWork _uow;

        public CreateChequeVarioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(CreateChequeVarioCommand request, CancellationToken cancellationToken)
        {
            for (var attempt = 1; ; attempt++)
            {
                await ChequeVarioRules.EnsureNumeroDisponibleAsync(
                    _uow, request.BancoCode, request.CuentaBancariaNumero, request.NumeroCheque, request.NumeroControl,
                    cancellationToken);
                var cheque = new ChequeVario
                {
                    Code = await ChequeVarioRules.NextCodeAsync(_uow, cancellationToken),
                    Estado = EstadoPagoProveedor.Pendiente
                };

                await ChequeVarioRules.ApplyCabeceraAsync(_uow, cheque, request, cancellationToken);
                await _uow.Contabilidad.Transacciones.ChequesVarios.AddAsync(cheque, cancellationToken);

                try
                {
                    await _uow.SaveChangesAsync(cancellationToken);
                }
                catch (DbUpdateException) when (attempt < MaxAttempts)
                {
                    _uow.ClearTracking();
                    continue;
                }

                var code = cheque.Code;
                _uow.ClearTracking();
                return (await ChequeVarioMapper.LoadAsync(_uow, code, cancellationToken))!;
            }
        }
    }
}
