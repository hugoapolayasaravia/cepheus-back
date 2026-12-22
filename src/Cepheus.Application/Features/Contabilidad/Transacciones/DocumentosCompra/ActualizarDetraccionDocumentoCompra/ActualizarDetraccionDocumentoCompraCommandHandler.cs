using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarDetraccionDocumentoCompra
{
    public class ActualizarDetraccionDocumentoCompraCommandHandler
        : IRequestHandler<ActualizarDetraccionDocumentoCompraCommand, DocumentoCompraResponse>
    {
        private readonly IUnitOfWork _uow;

        public ActualizarDetraccionDocumentoCompraCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DocumentoCompraResponse> Handle(
            ActualizarDetraccionDocumentoCompraCommand request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();

            var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .Include(d => d.Proveedor)
                .Include(d => d.Detalles)
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo && d.ProveedorCode == prv && d.NumeroDocumento == numero,
                    cancellationToken)
                ?? throw new KeyNotFoundException($"Documento {tdo} {numero} del proveedor {prv} no encontrado.");

            var tipoBien = Clean(request.TipoBienCode);
            var tipoOperacion = Clean(request.TipoOperacionCode);

            if (tipoBien != doc.TipoBienCode || tipoOperacion != doc.TipoOperacionCode)
            {
                await DocumentoCompraEdicionRules.EnsureNotInDetraccionAsync(
                    _uow, doc, "cambio de tipo de bien / tipo de operación", cancellationToken);
            }

            if (tipoBien is not null)
            {
                var cta = doc.Proveedor.DetractionAccount;
                if (string.IsNullOrWhiteSpace(cta) || cta.Trim().Length != 11)
                {
                    throw new InvalidOperationException("El proveedor no tiene cuenta corriente de detracción (11 dígitos).");
                }

                var bienActivo = await _uow.Facturacion.Catalogos.TiposBien.Query()
                    .Where(t => t.Code == tipoBien).Select(t => (bool?)t.IsActive).FirstOrDefaultAsync(cancellationToken);
                var opActivo = await _uow.Facturacion.Catalogos.TiposOperacion.Query()
                    .Where(t => t.Code == tipoOperacion).Select(t => (bool?)t.IsActive).FirstOrDefaultAsync(cancellationToken);
                if (bienActivo is null) throw new InvalidOperationException("El tipo de bien indicado no existe.");
                if (opActivo is null) throw new InvalidOperationException("El tipo de operación indicado no existe.");
                if (tipoBien != doc.TipoBienCode && bienActivo == false)
                    throw new InvalidOperationException($"El tipo de bien {tipoBien} está inactivo.");
                if (tipoOperacion != doc.TipoOperacionCode && opActivo == false)
                    throw new InvalidOperationException($"El tipo de operación {tipoOperacion} está inactivo.");
            }

            doc.TipoBienCode = tipoBien;
            doc.TipoOperacionCode = tipoOperacion;
            doc.NumeroDetraccion = string.IsNullOrWhiteSpace(request.NumeroDetraccion)
                ? null
                : request.NumeroDetraccion.Trim().PadLeft(10, '0');
            doc.FechaEmisionDetraccion = request.FechaEmisionDetraccion?.Date;
            doc.MontoDetraccionSol = request.MontoDetraccionSol;

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El documento fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            var response = DocumentoCompraMapper.Map(doc);
            response.TipoCambioVenta = await DocumentoCompraTipoCambioResolver.GetVentaAsync(
                _uow, doc.MonedaCode, doc.TipoCambioFecha, cancellationToken);
            return response;
        }

        private static string? Clean(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();
    }
}
