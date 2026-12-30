using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.UpdateChequeVario
{
    /// <summary>Legacy ue_set_btn_mod_dw: con asiento generado no se edita.</summary>
    public class UpdateChequeVarioCommandHandler : IRequestHandler<UpdateChequeVarioCommand, ChequeVarioResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateChequeVarioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(UpdateChequeVarioCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            var cheque = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .Include(c => c.Lineas)
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

            ChequeVarioRules.EnsureEditable(cheque);
            await ChequeVarioRules.ApplyCabeceraAsync(_uow, cheque, request, cancellationToken);

            await _uow.SaveChangesAsync(cancellationToken);
            _uow.ClearTracking();

            return (await ChequeVarioMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
