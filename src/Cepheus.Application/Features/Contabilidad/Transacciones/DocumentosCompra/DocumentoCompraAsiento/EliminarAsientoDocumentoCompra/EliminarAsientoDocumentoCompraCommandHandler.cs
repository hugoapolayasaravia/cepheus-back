using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.EliminarAsientoDocumentoCompra
{
    /// <summary>
    /// Anula el asiento de provisión del documento (legacy: fc_AnulaAsiento(asiento, "P", ...) al pedir anular la
    /// provisión) y deja el documento sin asiento. Solo con el documento Pendiente, sin pagos y fuera de una detracción.
    /// </summary>
    public class EliminarAsientoDocumentoCompraCommandHandler : IRequestHandler<EliminarAsientoDocumentoCompraCommand, DocumentoCompraAsientoResponse>
    {
        private readonly IUnitOfWork _uow;

        public EliminarAsientoDocumentoCompraCommandHandler(IUnitOfWork uow) => _uow = uow;

        public Task<DocumentoCompraAsientoResponse> Handle(EliminarAsientoDocumentoCompraCommand r, CancellationToken ct)
            => _uow.ExecuteInTransactionAsync(token => EliminarAsync(r, token), IsolationLevel.ReadCommitted, ct);

        private async Task<DocumentoCompraAsientoResponse> EliminarAsync(EliminarAsientoDocumentoCompraCommand r, CancellationToken ct)
        {
            var tipo = r.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = r.ProveedorCode.Trim();
            var num = r.NumeroDocumento.Trim();

            var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tipo && d.ProveedorCode == prv && d.NumeroDocumento == num, ct)
                ?? throw new KeyNotFoundException($"Documento {tipo} {num} del proveedor {prv} no encontrado.");

            var codigo = (doc.AsientoProvisionCode ?? string.Empty).Trim();
            if (codigo.Length != AsientoContableRules.CodigoLength)
            {
                throw new InvalidOperationException("El documento no tiene asiento de provisión.");
            }

            if (doc.PagadoSol > 0 || doc.Estado != EstadoDocumentoCompra.Pendiente)
            {
                throw new InvalidOperationException($"Documento {tipo} {num} {prv} ... tiene pagos ...");
            }

            await DocumentoCompraEdicionRules.EnsureNotInDetraccionAsync(_uow, doc, "anulación del asiento", ct);

            await AsientoAnulacionService.AnularAsync(_uow, codigo, ct);
            doc.AsientoProvisionCode = null;
            await _uow.SaveChangesAsync(ct);

            return new DocumentoCompraAsientoResponse
            {
                ComprobantePagoCode = tipo,
                ProveedorCode = prv,
                NumeroDocumento = num,
                AsientoCodigo = codigo,
                Message = $"Asiento {codigo} anulado."
            };
        }
    }
}
