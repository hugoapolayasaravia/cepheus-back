using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.UpdateDocumentoCompra
{
    public class UpdateDocumentoCompraCommandHandler : IRequestHandler<UpdateDocumentoCompraCommand, DocumentoCompraResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateDocumentoCompraCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DocumentoCompraResponse> Handle(
            UpdateDocumentoCompraCommand request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();

            var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .Include(d => d.Proveedor)
                .Include(d => d.Detalles)
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo && d.NumeroDocumento == numero && d.ProveedorCode == prv,
                    cancellationToken);

            if (doc is null)
            {
                throw new KeyNotFoundException($"Documento {tdo} {numero} del proveedor {prv} no encontrado.");
            }

            if (doc.Estado != EstadoDocumentoCompra.Pendiente)
            {
                throw new InvalidOperationException(
                    $"El documento está en estado '{doc.Estado}' y ya no admite edición.");
            }

            if (doc.PagadoSol > 0)
            {
                throw new InvalidOperationException("El documento ya tiene pagos registrados y no admite edición.");
            }

            if (!string.IsNullOrWhiteSpace(doc.AsientoProvisionCode))
            {
                throw new InvalidOperationException(
                    $"El documento ya generó el asiento de provisión {doc.AsientoProvisionCode} y no admite edición.");
            }

            await DocumentoCompraActivosGuard.ValidarCabeceraAsync(_uow, request, doc, cancellationToken);

            var monedaCode = request.MonedaCode.Trim().ToUpperInvariant();
            var esSoles = monedaCode == DocumentoCompraRules.MonedaSoles;
            var formaPagoCode = request.FormaPagoCode.Trim().ToUpperInvariant();

            // Legacy: un documento incluido en una detracción solo bloquea el tipo de bien y el tipo de operación.
            if (Clean(request.TipoBienCode) != doc.TipoBienCode || Clean(request.TipoOperacionCode) != doc.TipoOperacionCode)
            {
                await DocumentoCompraEdicionRules.EnsureNotInDetraccionAsync(
                    _uow, doc, "cambio de tipo de bien / tipo de operación", cancellationToken);
            }

            // Documento ligado a una orden: la moneda debe seguir siendo la de la orden.
            if (!string.IsNullOrWhiteSpace(doc.OrdenCode) && monedaCode != doc.MonedaCode)
            {
                throw new InvalidOperationException("El documento está ligado a una orden y no admite cambiar la moneda.");
            }

            DateTime? fechaDocumento = request.FechaDocumento?.Date;
            DateOnly? tipoCambioFecha = esSoles ? null : request.TipoCambioFecha;
            if (DocumentoCompraRules.EsNotaCreditoDebito(doc.ComprobantePagoCode))
            {
                var otdo = Clean(request.DocumentoOrigenComprobantePagoCode);
                var onum = request.DocumentoOrigenNumero?.Trim();
                var origen = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.ComprobantePagoCode == otdo && d.NumeroDocumento == onum && d.ProveedorCode == prv,
                        cancellationToken)
                    ?? throw new InvalidOperationException("El documento origen no existe para este proveedor.");
                fechaDocumento = origen.FechaEmision.Date;
                if (!esSoles && origen.TipoCambioFecha is not null) tipoCambioFecha = origen.TipoCambioFecha;
            }

            var vencimiento = await DocumentoCompraActivosGuard.CalcularVencimientoAsync(
                _uow, formaPagoCode, request.FechaEmision, request.FechaVencimiento, cancellationToken);
            if (vencimiento < request.FechaEmision.Date)
            {
                throw new InvalidOperationException("La fecha de vencimiento no puede ser anterior a la fecha de emisión.");
            }

            doc.FechaEmision = request.FechaEmision.Date;
            doc.FechaRecepcion = request.FechaRecepcion.Date;
            doc.FechaDocumento = fechaDocumento;
            doc.FechaVencimiento = vencimiento;
            doc.FormaPagoCode = formaPagoCode;
            doc.MonedaCode = monedaCode;
            doc.TipoCambioFecha = tipoCambioFecha;
            doc.NoGravableSol = request.NoGravableSol;
            doc.ServicioSol = request.ServicioSol;
            doc.IgvExteriorSol = request.IgvExteriorSol;
            doc.Glosa = request.Glosa.Trim();
            doc.Origen = System.Enum.Parse<OrigenDocumentoCompra>(request.Origen, true);
            // La procedencia de un documento ligado a una orden no cambia.
            if (string.IsNullOrWhiteSpace(doc.OrdenCode))
            {
                doc.Procedencia = string.IsNullOrWhiteSpace(request.Procedencia)
                    ? null
                    : System.Enum.Parse<ProcedenciaDocumentoCompra>(request.Procedencia, true);
            }
            doc.TipoBienCode = Clean(request.TipoBienCode);
            doc.TipoOperacionCode = Clean(request.TipoOperacionCode);
            doc.OperacionDetraccion = request.OperacionDetraccion?.Trim();
            doc.ConstanciaDetraccion = request.ConstanciaDetraccion?.Trim();
            doc.FechaConstanciaDetraccion = request.FechaConstanciaDetraccion?.Date;
            doc.NumeroDetraccion = request.NumeroDetraccion?.Trim();
            doc.FechaEmisionDetraccion = request.FechaEmisionDetraccion?.Date;
            doc.MontoDetraccionSol = request.MontoDetraccionSol;
            doc.DocumentoOrigenComprobantePagoCode = Clean(request.DocumentoOrigenComprobantePagoCode);
            doc.DocumentoOrigenNumero = string.IsNullOrWhiteSpace(request.DocumentoOrigenNumero)
                ? null
                : request.DocumentoOrigenNumero.Trim();
            doc.OrdenCompraAdministracionCode = Clean(request.OrdenCompraAdministracionCode);
            doc.RowVersion = request.RowVersion;

            // Cambia la fórmula (fecha de emisión, montos digitados): se recalcula.
            await DocumentoCompraTotalsCalculator.RecalculateAsync(
                _uow, doc, cancellationToken,
                new DocumentoCompraTotalesManuales(
                    request.IgvManualSol, request.RentaManualSol, request.FonaviManualSol, request.IgvExteriorSol));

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
