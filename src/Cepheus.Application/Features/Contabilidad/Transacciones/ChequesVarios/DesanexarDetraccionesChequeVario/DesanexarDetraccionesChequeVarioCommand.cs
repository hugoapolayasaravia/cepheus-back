using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.DesanexarDetraccionesChequeVario
{
    public record DesanexarDetraccionesChequeVarioCommand(string Code) : IRequest<ChequeVarioResponse>;

    public class DesanexarDetraccionesChequeVarioCommandValidator : AbstractValidator<DesanexarDetraccionesChequeVarioCommand>
    {
        public DesanexarDetraccionesChequeVarioCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        }
    }

    /// <summary>Legacy COM_SP_DEL_DETRACCION_COM_CHE: borra las líneas del cheque y libera los lotes anexados.</summary>
    public class DesanexarDetraccionesChequeVarioCommandHandler : IRequestHandler<DesanexarDetraccionesChequeVarioCommand, ChequeVarioResponse>
    {
        private readonly IUnitOfWork _uow;

        public DesanexarDetraccionesChequeVarioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(DesanexarDetraccionesChequeVarioCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            var cheque = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .Include(c => c.Lineas)
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

            ChequeVarioRules.EnsureEditable(cheque);

            var lotes = await _uow.Contabilidad.Transacciones.Detracciones.Query()
                .Where(d => d.ChequeCode == code).ToListAsync(cancellationToken);
            if (lotes.Count == 0)
            {
                throw new InvalidOperationException("El cheque no está anexado a ninguna detracción.");
            }

            foreach (var lote in lotes)
            {
                lote.ChequeCode = null;
                lote.AsientoCode = null;
            }

            foreach (var linea in cheque.Lineas.ToList())
            {
                cheque.Lineas.Remove(linea);
                _uow.Contabilidad.Transacciones.ChequeVarioLineas.Remove(linea);
            }

            ChequeVarioRules.Totalizar(cheque);

            await _uow.SaveChangesAsync(cancellationToken);
            _uow.ClearTracking();

            return (await ChequeVarioMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
