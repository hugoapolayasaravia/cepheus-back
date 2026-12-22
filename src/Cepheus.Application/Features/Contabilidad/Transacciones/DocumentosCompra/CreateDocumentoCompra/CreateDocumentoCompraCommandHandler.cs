using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.CreateDocumentoCompra
{
    public class CreateDocumentoCompraCommandHandler : IRequestHandler<CreateDocumentoCompraCommand, DocumentoCompraResponse>
    {
        private readonly IUnitOfWork _uow;

        public CreateDocumentoCompraCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DocumentoCompraResponse> Handle(
            CreateDocumentoCompraCommand request, CancellationToken cancellationToken)
        {
            var tdo = request.ComprobantePagoCode.Trim().ToUpperInvariant();
            var numero = request.NumeroDocumento.Trim();
            var prv = request.ProveedorCode.Trim().ToUpperInvariant();

            var existe = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .AnyAsync(d => d.ComprobantePagoCode == tdo && d.NumeroDocumento == numero && d.ProveedorCode == prv,
                    cancellationToken);

            if (existe)
            {
                throw new InvalidOperationException(
                    $"Ya existe el documento {tdo} {numero} del proveedor {prv}.");
            }

            await DocumentoCompraActivosGuard.ValidarCabeceraAsync(_uow, request, null, cancellationToken);
            foreach (var l in request.Detalles)
            {
                await DocumentoCompraActivosGuard.ValidarLineaAsync(
                    _uow, l.PlantaCode, l.CuentaContableCode, l.UnidadMedidaCode, null, cancellationToken);
            }

            var monedaCode = request.MonedaCode.Trim().ToUpperInvariant();
            var esSoles = monedaCode == DocumentoCompraRules.MonedaSoles;
            var formaPagoCode = request.FormaPagoCode.Trim().ToUpperInvariant();
            var emision = request.FechaEmision.Date;
            var ordenCode = Clean(request.OrdenCode);
            var plantaOrden = Clean(request.PlantaCode);
            var procedencia = string.IsNullOrWhiteSpace(request.Procedencia)
                ? (ProcedenciaDocumentoCompra?)null
                : System.Enum.Parse<ProcedenciaDocumentoCompra>(request.Procedencia, true);

            if (ordenCode is not null)
            {
                if (procedencia is not (ProcedenciaDocumentoCompra.OrdenCompra or ProcedenciaDocumentoCompra.OrdenServicio))
                {
                    throw new InvalidOperationException("La procedencia debe ser Orden de Compra u Orden de Servicio para ligar una orden.");
                }
                if (plantaOrden is null)
                {
                    throw new InvalidOperationException("Indique la planta de la orden.");
                }
                if (request.Detalles.Any(l => string.IsNullOrWhiteSpace(l.OrdenItemCode)))
                {
                    throw new InvalidOperationException("Todas las líneas de un documento ligado a una orden deben provenir de la orden.");
                }
            }
            else if (request.Detalles.Any(l => !string.IsNullOrWhiteSpace(l.OrdenItemCode)))
            {
                throw new InvalidOperationException("Hay líneas de orden sin indicar la orden.");
            }

            // Notas de crédito / débito: heredan fecha del documento y tipo de cambio del documento que corrigen.
            DateTime? fechaDocumento = request.FechaDocumento?.Date;
            DateOnly? tipoCambioFecha = esSoles ? null : request.TipoCambioFecha;
            if (DocumentoCompraRules.EsNotaCreditoDebito(tdo))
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
                _uow, formaPagoCode, emision, request.FechaVencimiento, cancellationToken);
            if (vencimiento < emision)
            {
                throw new InvalidOperationException("La fecha de vencimiento no puede ser anterior a la fecha de emisión.");
            }

            var doc = new DocumentoCompra
            {
                ComprobantePagoCode = tdo,
                NumeroDocumento = numero,
                ProveedorCode = prv,
                FechaEmision = emision,
                FechaRecepcion = request.FechaRecepcion.Date,
                FechaDocumento = fechaDocumento,
                FechaVencimiento = vencimiento,
                FormaPagoCode = formaPagoCode,
                MonedaCode = monedaCode,
                TipoCambioFecha = tipoCambioFecha,
                NoGravableSol = request.NoGravableSol,
                ServicioSol = request.ServicioSol,
                IgvExteriorSol = request.IgvExteriorSol,
                Glosa = request.Glosa.Trim(),
                Origen = System.Enum.Parse<OrigenDocumentoCompra>(request.Origen, true),
                Procedencia = procedencia,
                PlantaCode = ordenCode is null ? null : plantaOrden,
                OrdenCode = ordenCode is null ? null : ordenCode.PadLeft(6, '0'),
                Estado = EstadoDocumentoCompra.Pendiente,
                TipoBienCode = Clean(request.TipoBienCode),
                TipoOperacionCode = Clean(request.TipoOperacionCode),
                OperacionDetraccion = request.OperacionDetraccion?.Trim(),
                ConstanciaDetraccion = request.ConstanciaDetraccion?.Trim(),
                FechaConstanciaDetraccion = request.FechaConstanciaDetraccion?.Date,
                NumeroDetraccion = request.NumeroDetraccion?.Trim(),
                FechaEmisionDetraccion = request.FechaEmisionDetraccion?.Date,
                MontoDetraccionSol = request.MontoDetraccionSol,
                DocumentoOrigenComprobantePagoCode = Clean(request.DocumentoOrigenComprobantePagoCode),
                DocumentoOrigenNumero = request.DocumentoOrigenNumero?.Trim(),
                OrdenCompraAdministracionCode = Clean(request.OrdenCompraAdministracionCode),
                PagadoSol = 0
            };

            if (string.IsNullOrWhiteSpace(doc.DocumentoOrigenNumero))
            {
                doc.DocumentoOrigenNumero = null;
            }

            var item = 1;
            foreach (var line in request.Detalles)
            {
                doc.Detalles.Add(new DocumentoCompraDetalle
                {
                    ComprobantePagoCode = tdo,
                    NumeroDocumento = numero,
                    ProveedorCode = prv,
                    ItemNumber = item++,
                    PlantaCode = line.PlantaCode.Trim().ToUpperInvariant(),
                    CuentaContableCode = line.CuentaContableCode.Trim().ToUpperInvariant(),
                    AnexoTipoCode = Clean(line.AnexoTipoCode),
                    AnexoCode = Clean(line.AnexoCode),
                    Detalle = line.Detalle.Trim(),
                    Cantidad = line.Cantidad,
                    UnidadMedidaCode = line.UnidadMedidaCode.Trim().ToUpperInvariant(),
                    PrecioSol = line.PrecioSol,
                    ParcialSol = DocumentoCompraTotalsCalculator.CalculateLineTotal(line.Cantidad, line.PrecioSol),
                    NumeroGuiaVenta = line.NumeroGuiaVenta?.Trim(),
                    ProductoTipoCode = Clean(line.ProductoTipoCode),
                    ProductoCode = Clean(line.ProductoCode),
                    OrdenItemCode = Clean(line.OrdenItemCode)
                });
            }

            if (doc.OrdenCode is not null)
            {
                var tcVenta = await DocumentoCompraTipoCambioResolver.GetVentaAsync(
                    _uow, doc.MonedaCode, doc.TipoCambioFecha, cancellationToken);
                var servicio = await DocumentoCompraOrdenService.AplicarAsync(_uow, doc, tcVenta, cancellationToken);
                if (servicio > 0) doc.ServicioSol = servicio;
            }

            await DocumentoCompraTotalsCalculator.RecalculateAsync(
                _uow, doc, cancellationToken,
                new DocumentoCompraTotalesManuales(
                    request.IgvManualSol, request.RentaManualSol, request.FonaviManualSol, request.IgvExteriorSol));

            await _uow.Contabilidad.Transacciones.DocumentosCompra.AddAsync(doc, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            var response = DocumentoCompraMapper.Map(doc);
            response.TipoCambioVenta = await DocumentoCompraTipoCambioResolver.GetVentaAsync(
                _uow, doc.MonedaCode, doc.TipoCambioFecha, cancellationToken);
            return response;
        }

        private static string? Clean(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();
    }
}
