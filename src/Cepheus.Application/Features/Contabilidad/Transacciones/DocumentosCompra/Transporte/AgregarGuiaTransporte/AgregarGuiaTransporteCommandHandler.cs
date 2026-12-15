using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.AgregarGuiaTransporte
{
    /// <summary>
    /// Legacy ue_pasa_guia + ue_carga_detalle_transportistas: asigna la guía al documento y carga sus líneas
    /// de transporte (cuenta del producto, tarifa del flete). Todo en una transacción.
    /// </summary>
    public class AgregarGuiaTransporteCommandHandler
        : IRequestHandler<AgregarGuiaTransporteCommand, DocumentoCompraResponse>
    {
        private readonly IUnitOfWork _uow;

        public AgregarGuiaTransporteCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DocumentoCompraResponse> Handle(
            AgregarGuiaTransporteCommand request, CancellationToken cancellationToken)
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

                    DocumentoCompraEdicionRules.EnsureEditable(doc, "agregar guías de transporte");
                    await DocumentoCompraEdicionRules.EnsureNotInDetraccionAsync(_uow, doc, "agregar guías de transporte", ct);

                    var guia = await _uow.Facturacion.Transacciones.GuiasRemisionVenta.Query()
                        .AsNoTracking()
                        .Include(g => g.Transportista)
                        .FirstOrDefaultAsync(g => g.Number == guiaNumber, ct)
                        ?? throw new KeyNotFoundException($"La guía {guiaNumber} no existe.");

                    if (!string.Equals(guia.Transportista.DocumentNumber.Trim(), doc.Proveedor.DocumentNumber.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"La guía {guiaNumber} no pertenece al transportista (RUC) del proveedor {prv}.");
                    }

                    var yaAsignada = await _uow.Contabilidad.Transacciones.DocumentoCompraGuiasTransporte.Query()
                        .AnyAsync(t => t.GuiaNumber == guiaNumber, ct);
                    if (yaAsignada)
                    {
                        throw new InvalidOperationException($"La guía {guiaNumber} ya está asignada a un documento.");
                    }

                    var lineas = await TransporteValorizador.BuildAsync(_uow, guiaNumber, ct);

                    await _uow.Contabilidad.Transacciones.DocumentoCompraGuiasTransporte.AddAsync(
                        new DocumentoCompraGuiaTransporte
                        {
                            ComprobantePagoCode = tdo,
                            NumeroDocumento = numero,
                            ProveedorCode = prv,
                            GuiaNumber = guiaNumber,
                            PlantaCode = guia.PlantCode,
                            FechaEmisionGuia = guia.IssueDate,
                            FechaEmisionDocumento = doc.FechaEmision,
                            TransportistaCode = guia.TransportistaCode
                        }, ct);

                    var item = doc.Detalles.Count == 0 ? 0 : doc.Detalles.Max(d => d.ItemNumber);
                    foreach (var l in lineas)
                    {
                        // Legacy: si ya existe la línea (cuenta + guía + producto) no se duplica.
                        var existe = doc.Detalles.Any(d => d.CuentaContableCode == l.CuentaContableCode
                                                           && d.NumeroGuiaVenta == l.GuiaNumber
                                                           && d.ProductoTipoCode == l.ProductoTipoCode
                                                           && d.ProductoCode == l.ProductoCode);
                        if (existe) continue;

                        var detalle = new DocumentoCompraDetalle
                        {
                            ComprobantePagoCode = tdo,
                            ProveedorCode = prv,
                            NumeroDocumento = numero,
                            ItemNumber = ++item,
                            PlantaCode = l.PlantaCode,
                            CuentaContableCode = l.CuentaContableCode,
                            Detalle = l.Detalle,
                            Cantidad = l.Cantidad,
                            UnidadMedidaCode = l.UnidadMedidaCode,
                            PrecioSol = l.PrecioSol,
                            ParcialSol = DocumentoCompraTotalsCalculator.CalculateLineTotal(l.Cantidad, l.PrecioSol),
                            NumeroGuiaVenta = l.GuiaNumber,
                            ProductoTipoCode = l.ProductoTipoCode,
                            ProductoCode = l.ProductoCode
                        };
                        doc.Detalles.Add(detalle);
                        await _uow.Contabilidad.Transacciones.DocumentoCompraDetalles.AddAsync(detalle, ct);
                    }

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
