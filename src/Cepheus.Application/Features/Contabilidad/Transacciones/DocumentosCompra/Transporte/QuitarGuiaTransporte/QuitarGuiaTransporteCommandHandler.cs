using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.QuitarGuiaTransporte
{
    /// <summary>Quita la guía del documento y las líneas de transporte que se cargaron con ella.</summary>
    public class QuitarGuiaTransporteCommandHandler
        : IRequestHandler<QuitarGuiaTransporteCommand, DocumentoCompraResponse>
    {
        private readonly IUnitOfWork _uow;

        public QuitarGuiaTransporteCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DocumentoCompraResponse> Handle(
            QuitarGuiaTransporteCommand request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();
            var guiaNumber = request.GuiaNumber.Trim();

            try
            {
                await _uow.ExecuteInTransactionAsync(async ct =>
                {
                    var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                        .Include(d => d.Proveedor)
                        .Include(d => d.Detalles)
                        .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo && d.ProveedorCode == prv && d.NumeroDocumento == numero, ct)
                        ?? throw new KeyNotFoundException($"Documento {tdo} {numero} del proveedor {prv} no encontrado.");

                    DocumentoCompraEdicionRules.EnsureEditable(doc, "quitar guías de transporte");
                    await DocumentoCompraEdicionRules.EnsureNotInDetraccionAsync(_uow, doc, "quitar guías de transporte", ct);

                    var asignacion = await _uow.Contabilidad.Transacciones.DocumentoCompraGuiasTransporte.Query()
                        .FirstOrDefaultAsync(t => t.ComprobantePagoCode == tdo && t.ProveedorCode == prv
                                                  && t.NumeroDocumento == numero && t.GuiaNumber == guiaNumber, ct)
                        ?? throw new KeyNotFoundException($"La guía {guiaNumber} no está asignada al documento.");

                    foreach (var linea in doc.Detalles.Where(d => d.NumeroGuiaVenta == guiaNumber).ToList())
                    {
                        doc.Detalles.Remove(linea);
                        _uow.Contabilidad.Transacciones.DocumentoCompraDetalles.Remove(linea);
                    }

                    _uow.Contabilidad.Transacciones.DocumentoCompraGuiasTransporte.Remove(asignacion);

                    await DocumentoCompraTotalsCalculator.RecalculateAsync(_uow, doc, ct);
                    await _uow.SaveChangesAsync(ct);
                    return true;
                }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El documento fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return await TransporteRespuesta.CargarAsync(_uow, tdo, prv, numero, cancellationToken);
        }
    }
}
