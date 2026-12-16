using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using Cepheus.Application.Features.Facturacion.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.SetChequeMixtoDocumentos
{
    /// <summary>
    /// Legacy ue_carga_detalle + ue_control + ue_set_btn_grb_data (paso 2) + ue_actualizache + actualiza_doc.
    /// Define los documentos de compra y de venta del cheque, calcula pagos, retención y totales, y actualiza el saldo y
    /// estado de cada documento, todo en una sola transacción.
    ///
    /// Compras: igual que Pagos a Proveedores (retención solo sobre ellas).
    /// Ventas: lo aplicado es el menor entre el monto y el pendiente; el exceso es la diferencia. Total del cheque =
    /// |compras - retención - |ventas||.
    /// </summary>
    public class SetChequeMixtoDocumentosCommandHandler
        : IRequestHandler<SetChequeMixtoDocumentosCommand, ChequeMixtoResponse>
    {
        private readonly IUnitOfWork _uow;

        public SetChequeMixtoDocumentosCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeMixtoResponse> Handle(
            SetChequeMixtoDocumentosCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            try
            {
                await _uow.ExecuteInTransactionAsync(async ct =>
                {
                    await AplicarAsync(code, request, ct);
                    return true;
                }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El cheque o un documento fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            _uow.ClearTracking();
            return (await ChequeMixtoMapper.LoadAsync(_uow, code, cancellationToken))!;
        }

        private async Task AplicarAsync(string code, SetChequeMixtoDocumentosCommand request, CancellationToken ct)
        {
            var pago = await _uow.Contabilidad.Transacciones.PagosProveedor.Query()
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

            ChequeMixtoRules.EnsureTipoMixto(pago);
            PagoProveedorRules.EnsureEditable(pago, pago.Tipo);
            await PagoProveedorRules.EnsurePeriodOpenAsync(_uow, pago.FechaEmision, ct);

            var clienteCode = (pago.ClienteCode ?? string.Empty).Trim();
            if (clienteCode.Length == 0)
            {
                throw new InvalidOperationException("El cheque no tiene cliente asociado al RUC del proveedor.");
            }

            // ---------------------------------------------------------------- Documentos de compra
            var oldLines = pago.Detalles.ToList();
            var oldByKey = oldLines.ToDictionary(l => PagoProveedorRecalculator.Key(l));
            var oldAbsByKey = oldLines
                .GroupBy(l => PagoProveedorRecalculator.Key(l))
                .ToDictionary(g => g.Key, g => g.Sum(l => Math.Abs(l.PagoSol)));

            var requested = request.Compras
                .Select(d => (Tdo: PagoProveedorRules.Normalize(d.ComprobantePagoCode), Num: d.NumeroDocumento.Trim(), Input: d))
                .ToList();

            var docs = new Dictionary<string, DocumentoCompra>();
            var keysToLoad = requested.Select(r => (r.Tdo, r.Num))
                .Concat(oldLines.Select(l => (l.ComprobantePagoCode, l.NumeroDocumento)))
                .Distinct()
                .ToList();

            foreach (var (tdo, num) in keysToLoad)
            {
                var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                    .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo
                                              && d.NumeroDocumento == num
                                              && d.ProveedorCode == pago.ProveedorCode, ct)
                    ?? throw new KeyNotFoundException(
                        $"Documento {tdo} {num} del proveedor {pago.ProveedorCode} no encontrado.");

                docs[PagoProveedorRecalculator.Key(tdo, num, pago.ProveedorCode)] = doc;
            }

            var finalLines = new List<PagoProveedorDetalle>();
            bool? primeraDetraccion = null;

            foreach (var (tdo, num, input) in requested)
            {
                var key = PagoProveedorRecalculator.Key(tdo, num, pago.ProveedorCode);
                var doc = docs[key];

                if (doc.MonedaCode != PagoProveedorRules.MonedaBase)
                {
                    throw new InvalidOperationException($"El documento {tdo} {num} no está en soles.");
                }

                if (string.IsNullOrWhiteSpace(doc.AsientoProvisionCode)
                    || doc.AsientoProvisionCode.Trim().Length != PagoProveedorRules.AsientoLength)
                {
                    throw new InvalidOperationException($"El documento {tdo} {num} no registra asiento de provisión.");
                }

                var anteriorAbs = oldAbsByKey.GetValueOrDefault(key);
                var disponible = doc.PendienteSol + anteriorAbs;
                if (disponible <= 0)
                {
                    throw new InvalidOperationException($"El documento {tdo} {num} no tiene saldo pendiente.");
                }

                var sign = PagoProveedorRules.Sign(tdo);
                var detraccion = PagoProveedorRules.TieneDetraccion(doc);

                var sugerido = sign * disponible;
                if (disponible == doc.TotalSol && detraccion)
                {
                    sugerido -= doc.MontoDetraccionSol;
                }

                var pagoSol = input.PagoSol ?? sugerido;
                if (pagoSol == 0)
                {
                    continue;
                }

                var validoPositivo = sign > 0 && pagoSol > 0 && pagoSol <= disponible;
                var validoNegativo = sign < 0 && pagoSol < 0 && pagoSol >= -disponible;
                if (!validoPositivo && !validoNegativo)
                {
                    // Legacy: en compras el monto no puede superar al pendiente ('Monto Errado').
                    var rango = sign > 0 ? $"entre 0 y {disponible:0.00}" : $"entre -{disponible:0.00} y 0";
                    throw new InvalidOperationException($"El pago del documento {tdo} {num} debe estar {rango}.");
                }

                if (primeraDetraccion is null)
                {
                    primeraDetraccion = detraccion;
                }
                else if (detraccion != primeraDetraccion && !(tdo == PagoProveedorRules.NotaCredito && primeraDetraccion == true))
                {
                    throw new InvalidOperationException(
                        $"El documento {tdo} {num} no puede ir en el mismo cheque: " +
                        "todos los documentos de compra deben tener el mismo estado de detracción.");
                }

                PagoProveedorDetalle line;
                if (oldByKey.TryGetValue(key, out var existing))
                {
                    line = existing;
                }
                else
                {
                    line = new PagoProveedorDetalle
                    {
                        PagoCode = pago.Code,
                        ComprobantePagoCode = tdo,
                        NumeroDocumento = num,
                        ProveedorCode = pago.ProveedorCode
                    };
                    pago.Detalles.Add(line);
                }

                line.TotalSol = sign * doc.TotalSol;
                line.PendienteSol = sign * disponible;
                line.PagoSol = pagoSol;
                line.AsientoProvisionCode = doc.AsientoProvisionCode.Trim();
                line.Detraccion = detraccion;

                finalLines.Add(line);
            }

            foreach (var old in oldLines.Where(o => !finalLines.Contains(o)))
            {
                pago.Detalles.Remove(old);
                _uow.Contabilidad.Transacciones.PagoProveedorDetalles.Remove(old);
            }

            pago.Detraccion = finalLines.Count > 0 && finalLines[0].Detraccion;

            await PagoProveedorRecalculator.ApplyRetentionAsync(_uow, pago, finalLines, docs, ct);

            var nuevoAbsByKey = finalLines
                .GroupBy(l => PagoProveedorRecalculator.Key(l))
                .ToDictionary(g => g.Key, g => g.Sum(l => Math.Abs(l.PagoSol)));

            foreach (var (key, doc) in docs)
            {
                PagoProveedorRecalculator.ApplyDocumentBalance(
                    doc, oldAbsByKey.GetValueOrDefault(key), nuevoAbsByKey.GetValueOrDefault(key), pago.FechaEmision);
            }

            // ---------------------------------------------------------------- Documentos de venta
            var filasVenta = await _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Query()
                .Where(r => r.ChequeCode == code && r.ChequeType == ChequeMixtoRules.TipoVenta)
                .ToListAsync(ct);

            var filasPorClave = filasVenta.ToDictionary(r => (r.TypeCode.Trim(), r.DocumentNumber.Trim()));
            var afectados = filasVenta
                .Select(r => (Tipo: r.TypeCode.Trim(), Numero: r.DocumentNumber.Trim(), Planta: (string?)null))
                .ToList();
            var ventasFinales = new List<ChequeMixtoDocumento>();
            var numeroCheque = (pago.NumeroCheque ?? string.Empty).Trim();

            foreach (var input in request.Ventas)
            {
                var tdo = input.ComprobantePagoCode.Trim();
                var num = input.NumeroDocumento.Trim();

                var planta = await ChequeMixtoRules.ResolvePlantaAsync(_uow, tdo, num, clienteCode, input.PlantaCode, ct);
                var doc = await CobranzaDocumentoService.LoadAsync(_uow, tdo, planta, num, clienteCode, null, ct)
                    ?? throw new KeyNotFoundException($"Documento de venta {tdo} {num} del cliente {clienteCode} no encontrado.");

                if (doc.ClienteCode.Trim() != clienteCode)
                {
                    throw new InvalidOperationException(
                        $"El documento de venta {tdo} {num} no pertenece al cliente {clienteCode}.");
                }

                if (doc.CurrencyCode != CobranzaRules.Moneda)
                {
                    throw new InvalidOperationException($"El documento de venta {tdo} {num} no está en soles.");
                }

                filasPorClave.TryGetValue((tdo, num), out var fila);
                var anteriorAbs = fila is null ? 0m : Math.Abs(fila.PaidSoles);

                // Un documento que el cheque ya aplicaba puede haber quedado Cancelado por este mismo cheque.
                if (fila is null && !doc.IsAvailable)
                {
                    throw new InvalidOperationException(
                        $"El documento de venta {tdo} {num} no está disponible: debe estar emitido, por cobrar, con asiento de provisión y sin letra.");
                }

                var disponible = doc.Pending + anteriorAbs;
                if (disponible <= 0)
                {
                    throw new InvalidOperationException($"El documento de venta {tdo} {num} no tiene saldo pendiente.");
                }

                var sign = ChequeMixtoRules.Sign(tdo);
                var pendiente = sign * disponible;
                var monto = input.PagoRealSol.HasValue ? sign * Math.Abs(input.PagoRealSol.Value) : pendiente;

                // Legacy: las filas con pago 0 se descartan.
                if (monto == 0)
                {
                    continue;
                }

                var aplicado = Math.Min(Math.Abs(monto), disponible);
                var pagoSol = sign * aplicado;
                var diferencia = monto - pagoSol;

                if (fila is null)
                {
                    fila = new ChequeMixtoDocumento
                    {
                        ChequeCode = pago.Code,
                        ChequeType = ChequeMixtoRules.TipoVenta,
                        TypeCode = tdo,
                        DocumentNumber = num,
                        ChequeNumber = numeroCheque,
                        BancoCode = pago.BancoCode
                    };
                    await _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.AddAsync(fila, ct);
                }

                fila.ProveedorCode = pago.ProveedorCode;
                fila.ClienteCode = clienteCode;
                fila.DocumentDate = doc.IssueDate;
                fila.DocumentDueDate = null;
                fila.CurrencyCode = PagoProveedorRules.MonedaBase;
                fila.DocumentTotalSoles = sign * doc.Total;
                fila.DocumentPendingSoles = pendiente;
                fila.PaidSoles = pagoSol;
                fila.RealPaidSoles = monto;
                fila.DocumentExchangeRate = 1m;
                fila.DifferenceSoles = diferencia;
                fila.ProvisionEntryNumber = string.IsNullOrWhiteSpace(doc.ProvisionEntry) ? null : doc.ProvisionEntry.Trim();
                fila.IsDetraction = false;
                fila.RetentionAmount = 0m;
                fila.RetentionBase = 0m;

                ventasFinales.Add(fila);
                afectados.Add((tdo, num, planta));
            }

            foreach (var vieja in filasVenta.Where(r => !ventasFinales.Contains(r)))
            {
                _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Remove(vieja);
            }

            // ---------------------------------------------------------------- Totales (legacy ue_actualizache)
            pago.PagoSolVenta = ventasFinales.Sum(r => r.RealPaidSoles);
            pago.TotalSol = Math.Abs(pago.PagoSol - pago.RetencionSol - Math.Abs(pago.PagoSolVenta));

            await _uow.SaveChangesAsync(ct);

            // Saldo y estado de los documentos de venta: se calcula desde lo guardado.
            await ChequeMixtoRules.ActualizarDocumentosVentaAsync(
                _uow, clienteCode, afectados, pago.FechaEmision, ct);

            await _uow.SaveChangesAsync(ct);
        }
    }
}
