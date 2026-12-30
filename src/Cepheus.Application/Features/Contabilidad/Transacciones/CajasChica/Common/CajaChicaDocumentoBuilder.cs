using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Comunes.TiposCambio.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosNotaIngreso.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.Common
{
    /// <summary>
    /// Documento de compra de una línea de caja chica, tal como lo creaba el legacy (co_exporta_cajachica_doc_compras y
    /// ue_set_btn_crear_docs): una línea de detalle, unidad NI (el legacy asignaba 'NIN' a una columna char(2): quedaba 'NI'), forma de pago 01 y origen caja chica.
    /// </summary>
    public static class CajaChicaDocumentoBuilder
    {
        public const string FormaPago = "01";
        public const string UnidadMedida = "NI";

        public static async Task<DocumentoCompra> BuildAsync(
            IUnitOfWork uow, CajaChica caja, CajaChicaDetalle d, int diasFormaPago, string asientoCodigo,
            IReadOnlyList<CajaChicaDetalle> documentosDeLaCaja, CancellationToken ct)
        {
            var s = CajaChicaAsientoService.ToSoles(d);
            var esBase = TipoCambioRules.EsMonedaBase(d.MonedaCode);
            var esNotaCredito = d.ComprobantePagoCode == AsientoNotaIngresoRules.NotaCreditoComprobanteCode;

            string? origenComprobante = null;
            string? origenNumero = null;

            if (esNotaCredito)
            {
                origenComprobante = d.DocumentoReferenciaComprobantePagoCode;
                origenNumero = d.DocumentoReferenciaNumero;

                if (string.IsNullOrWhiteSpace(origenComprobante) || string.IsNullOrWhiteSpace(origenNumero))
                {
                    throw new InvalidOperationException(
                        $"La nota de crédito {d.NumeroDocumento} de la caja no indica el documento que referencia.");
                }

                var enLaCaja = documentosDeLaCaja.Any(x => x.ComprobantePagoCode == origenComprobante
                                                          && x.NumeroDocumento == origenNumero
                                                          && x.ProveedorCode == d.ProveedorCode);

                var enCompras = enLaCaja || await uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                    .AnyAsync(x => x.ComprobantePagoCode == origenComprobante
                                   && x.NumeroDocumento == origenNumero
                                   && x.ProveedorCode == d.ProveedorCode, ct);

                if (!enCompras)
                {
                    throw new InvalidOperationException(
                        $"La nota de crédito {d.NumeroDocumento} referencia el documento {origenComprobante} {origenNumero}, " +
                        $"que no existe en el registro de compras del proveedor {d.ProveedorCode}.");
                }
            }

            var fechaEmision = d.FechaEmision.Date;
            var glosa = AsientoNotaIngresoRules.Truncate($"Generación desde caja chica número : {caja.Code}", 50);
            var detalle = AsientoNotaIngresoRules.Truncate(
                $"Caja Chica : {caja.Code} {(d.Concepto ?? string.Empty).Trim()}".Trim(), 50);

            var documento = new DocumentoCompra
            {
                ComprobantePagoCode = d.ComprobantePagoCode,
                NumeroDocumento = d.NumeroDocumento,
                ProveedorCode = d.ProveedorCode,
                FechaEmision = fechaEmision,
                FechaRecepcion = caja.IssueDate.Date,
                FechaVencimiento = fechaEmision.AddDays(diasFormaPago),
                FormaPagoCode = FormaPago,
                MonedaCode = d.MonedaCode,
                TipoCambioFecha = esBase ? null : DateOnly.FromDateTime(fechaEmision),
                ParcialSol = s.Parcial,
                IgvSol = s.Igv,
                NoGravableSol = s.NoGravable,
                RentaSol = s.Renta,
                FonaviSol = s.Fonavi,
                ServicioSol = s.Servicio,
                IgvExteriorSol = s.IgvExterior,
                TotalSol = s.Total,
                Glosa = glosa,
                Origen = OrigenDocumentoCompra.CajaChica,
                Estado = EstadoDocumentoCompra.Pendiente,
                DocumentoOrigenComprobantePagoCode = origenComprobante,
                DocumentoOrigenNumero = origenNumero,
                AsientoProvisionCode = asientoCodigo,
                PagadoSol = 0
            };
            documento.TotalDol = await DocumentoCompraTotalsCalculator.CalcularTotalDolAsync(uow, documento, ct);

            documento.Detalles.Add(new DocumentoCompraDetalle
            {
                ComprobantePagoCode = d.ComprobantePagoCode,
                NumeroDocumento = d.NumeroDocumento,
                ProveedorCode = d.ProveedorCode,
                ItemNumber = 1,
                PlantaCode = d.PlantaCode,
                CuentaContableCode = d.CuentaContableCode,
                AnexoTipoCode = d.AnexoTipoCode,
                AnexoCode = d.AnexoCode,
                Detalle = detalle,
                Cantidad = d.Cantidad,
                UnidadMedidaCode = UnidadMedida,
                PrecioSol = d.Cantidad == 0 ? 0m : Math.Round(s.Parcial / d.Cantidad, 2, MidpointRounding.AwayFromZero),
                ParcialSol = s.Parcial
            });

            return documento;
        }
    }
}
