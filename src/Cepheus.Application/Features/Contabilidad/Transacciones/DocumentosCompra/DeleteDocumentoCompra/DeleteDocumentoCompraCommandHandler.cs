using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DeleteDocumentoCompra
{
    /// <summary>
    /// Elimina el documento y sus líneas. Legacy: con asiento de provisión primero se anula el asiento (fc_AnulaAsiento) y luego
    /// se elimina, todo en una transacción. No se elimina si está cancelado, tiene pagos o está en una detracción.
    /// </summary>
    public class DeleteDocumentoCompraCommandHandler : IRequestHandler<DeleteDocumentoCompraCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public DeleteDocumentoCompraCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<Unit> Handle(DeleteDocumentoCompraCommand request, CancellationToken cancellationToken)
            => _uow.ExecuteInTransactionAsync(ct => EliminarAsync(request, ct), IsolationLevel.ReadCommitted, cancellationToken);

        private async Task<Unit> EliminarAsync(DeleteDocumentoCompraCommand request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();

            var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .Include(d => d.Detalles)
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo && d.ProveedorCode == prv && d.NumeroDocumento == numero,
                    cancellationToken);

            if (doc is null)
            {
                throw new KeyNotFoundException($"Documento {tdo} {numero} del proveedor {prv} no encontrado.");
            }

            var asiento = (doc.AsientoProvisionCode ?? string.Empty).Trim();
            if (asiento.Length == 0)
            {
                DocumentoCompraEdicionRules.EnsureEditable(doc, "eliminación");
            }
            else if (doc.Estado != EstadoDocumentoCompra.Pendiente || doc.PagadoSol > 0)
            {
                throw new InvalidOperationException("El documento está cancelado o tiene pagos y no admite eliminación.");
            }

            await DocumentoCompraEdicionRules.EnsureNotInDetraccionAsync(_uow, doc, "eliminación", cancellationToken);

            if (asiento.Length > 0)
            {
                await AsientoAnulacionService.AnularAsync(_uow, asiento, cancellationToken);
                doc.AsientoProvisionCode = null;
            }

            // Documento ligado a una orden: devuelve lo entregado y reabre la orden (legacy: anulación del documento).
            await DocumentoCompraOrdenService.RevertirAsync(_uow, doc, cancellationToken);

            foreach (var detalle in doc.Detalles.ToList())
            {
                _uow.Contabilidad.Transacciones.DocumentoCompraDetalles.Remove(detalle);
            }

            _uow.Contabilidad.Transacciones.DocumentosCompra.Remove(doc);
            await _uow.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
