using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.AnularChequeVario
{
    /// <summary>
    /// Legacy ue_set_btn_eli_bor. Sin asiento: se anula la operación (estado Anulado, se quitan las líneas y,
    /// opcionalmente, se libera el número de cheque). Con asiento: se anula el asiento y el cheque vuelve a Pendiente;
    /// al anular el asiento los documentos que el cheque canceló recuperan su saldo (el legacy no lo hacía y
    /// dejaba el documento pagado dos veces al regenerar el asiento).
    /// </summary>
    public class AnularChequeVarioCommandHandler : IRequestHandler<AnularChequeVarioCommand, ChequeVarioResponse>
    {
        private readonly IUnitOfWork _uow;

        public AnularChequeVarioCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(AnularChequeVarioCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            var cheque = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .Include(c => c.Lineas)
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

            if (cheque.Estado == EstadoPagoProveedor.Anulado)
            {
                throw new InvalidOperationException("Cheque ya se encuentra Anulado ...");
            }

            var asientoCode = (cheque.AsientoCancelacionCode ?? string.Empty).Trim();
            var tieneAsiento = asientoCode.Length == ChequeVarioRules.AsientoLength;

            var anularOperacion = request.AnularOperacion;
            var anularAsiento = request.AnularAsiento;
            var liberarCheque = request.LiberarCheque;

            if (anularOperacion)
            {
                anularAsiento = tieneAsiento;
                liberarCheque = true;
            }
            else
            {
                if (anularAsiento && !tieneAsiento)
                {
                    throw new InvalidOperationException("El cheque no tiene asiento de cancelación para anular.");
                }

                if (liberarCheque && tieneAsiento && !anularAsiento)
                {
                    throw new InvalidOperationException("Para liberar el cheque primero debe anular el asiento de cancelación.");
                }

                if (liberarCheque && string.IsNullOrWhiteSpace(cheque.NumeroCheque))
                {
                    throw new InvalidOperationException("El cheque no tiene número para liberar.");
                }
            }

            if (anularAsiento && tieneAsiento)
            {
                // Devuelve el saldo de los documentos que canceló el asiento.
                foreach (var linea in cheque.Lineas)
                {
                    if (linea.ComprobantePagoCode == ChequeVarioRules.SinDocumento || linea.NumeroDocumento is null)
                    {
                        continue;
                    }

                    var esCajaChica = !string.IsNullOrWhiteSpace(linea.CajaChicaCode);
                    if (!esCajaChica && !ChequeVarioRules.EsCuentaPorPagar(linea.CuentaContableCode))
                    {
                        continue;
                    }

                    var prv = linea.ProveedorCode ?? linea.AnexoCode;
                    var tdo = linea.ComprobantePagoCode;
                    var num = linea.NumeroDocumento;
                    var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                        .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo
                                                  && d.NumeroDocumento == num
                                                  && d.ProveedorCode == prv, cancellationToken);
                    if (doc is null)
                    {
                        continue;
                    }

                    var devuelveSol = esCajaChica ? doc.TotalSol : linea.MontoSol;
                    var devuelveDol = esCajaChica ? doc.TotalDol : linea.MontoDol;
                    ChequeVarioRules.AplicarPagoDocumento(doc, -devuelveSol, -devuelveDol, cheque.FechaEmision);

                    // Un documento solo se podía pagar con este cheque estando Pendiente: al devolver el pago vuelve a Pendiente
                    // (también los que llegaron con lo pagado = total, como los de detracción), no a Cancelado por pendiente <= 0.
                    doc.Estado = Cepheus.Domain.Contabilidad.Enum.EstadoDocumentoCompra.Pendiente;
                    doc.FechaCancelacion = null;
                }

                await AsientoAnulacionService.AnularAsync(_uow, asientoCode, cancellationToken);

                cheque.AsientoCancelacionCode = null;
                cheque.ComprobanteCajaBancosImpreso = false;

                // Legacy com_sp_upd_detraccion_asi (indicador 0): el lote anexado pierde el asiento.
                var lotesAsiento = await _uow.Contabilidad.Transacciones.Detracciones.Query()
                    .Where(d => d.ChequeCode == cheque.Code).ToListAsync(cancellationToken);
                foreach (var lote in lotesAsiento)
                {
                    lote.AsientoCode = null;
                }
                if (!anularOperacion)
                {
                    cheque.Estado = EstadoPagoProveedor.Pendiente;
                }
            }

            if (anularOperacion)
            {
                foreach (var linea in cheque.Lineas.ToList())
                {
                    cheque.Lineas.Remove(linea);
                    _uow.Contabilidad.Transacciones.ChequeVarioLineas.Remove(linea);
                }

                cheque.TotalSol = 0;
                cheque.TotalDol = 0;

                // Legacy com_sp_del_detraccion_com_che: al anular la operación se liberan los lotes anexados.
                var lotesAnexados = await _uow.Contabilidad.Transacciones.Detracciones.Query()
                    .Where(d => d.ChequeCode == cheque.Code).ToListAsync(cancellationToken);
                foreach (var lote in lotesAnexados)
                {
                    lote.ChequeCode = null;
                    lote.AsientoCode = null;
                }
                cheque.Estado = EstadoPagoProveedor.Anulado;
                cheque.FechaAnulacion = DateTime.UtcNow.Date;
            }

            if (liberarCheque)
            {
                cheque.NumeroCheque = string.Empty;
            }

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El cheque o un documento fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            _uow.ClearTracking();
            return (await ChequeVarioMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
