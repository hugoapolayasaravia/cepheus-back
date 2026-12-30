using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Domain.Contabilidad.Enum;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.GenerarAsientoChequeVario
{
    public record GenerarAsientoChequeVarioCommand(string Code) : IRequest<ChequeVarioResponse>;

    public class GenerarAsientoChequeVarioCommandValidator : AbstractValidator<GenerarAsientoChequeVarioCommand>
    {
        public GenerarAsientoChequeVarioCommandValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        }
    }

    /// <summary>
    /// Legacy ue_set_btn_generar + fc_genasicanprvvar + ue_set_btn_cancelar / ue_set_btn_cancelar4x. En una transacción:
    /// valida el cheque, arma el asiento, y cancela los documentos de compra que paga:
    ///   - líneas de caja chica (caja chica + documento + proveedor): el documento queda pagado por su total y Cancelado;
    ///   - líneas con cuenta 42/46 y documento: se suma lo pagado y queda Cancelado si se pagó todo el pendiente.
    /// </summary>
    public class GenerarAsientoChequeVarioCommandHandler : IRequestHandler<GenerarAsientoChequeVarioCommand, ChequeVarioResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly IChequeMixtoSettings _settings;

        public GenerarAsientoChequeVarioCommandHandler(IUnitOfWork uow, IChequeMixtoSettings settings)
        {
            _uow = uow;
            _settings = settings;
        }

        public async Task<ChequeVarioResponse> Handle(GenerarAsientoChequeVarioCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            try
            {
                await _uow.ExecuteInTransactionAsync(async ct =>
                {
                    var cheque = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                        .Include(c => c.Lineas)
                        .FirstOrDefaultAsync(c => c.Code == code, ct)
                        ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

                    if (cheque.Estado != EstadoPagoProveedor.Pendiente)
                    {
                        throw new InvalidOperationException("Asiento no puede ser generado: el cheque no está Pendiente.");
                    }

                    if (!string.IsNullOrWhiteSpace(cheque.AsientoCancelacionCode))
                    {
                        throw new InvalidOperationException(
                            $"El asiento de cancelación {cheque.AsientoCancelacionCode.Trim()} ya fue generado.");
                    }

                    if (string.IsNullOrWhiteSpace(cheque.NumeroCheque) && cheque.NumeroControl != ChequeVarioRules.SinCheque)
                    {
                        throw new InvalidOperationException("Nro. de Cheque no registrado ...");
                    }

                    if (cheque.Lineas.Count == 0)
                    {
                        throw new InvalidOperationException($"Cheque {code} no registra líneas ... Reintente ...");
                    }

                    ChequeVarioRules.Totalizar(cheque);
                    if (cheque.TotalSol <= 0)
                    {
                        throw new InvalidOperationException("El total debe ser mayor a cero.");
                    }

                    await ChequeVarioRules.EnsurePeriodOpenAsync(_uow, cheque.FechaEmision, ct);

                    // Cancelación de documentos (antes del asiento para que un error revierta todo).
                    foreach (var linea in cheque.Lineas.OrderBy(l => l.Item))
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
                        if (string.IsNullOrWhiteSpace(prv) || prv.Trim().Length != 5)
                        {
                            throw new InvalidOperationException(
                                $"Codigo de proveedor no registrado en documento : {linea.ComprobantePagoCode} {linea.NumeroDocumento}  ...");
                        }

                        var tdo = linea.ComprobantePagoCode;
                        var num = linea.NumeroDocumento;
                        var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                            .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo
                                                      && d.NumeroDocumento == num
                                                      && d.ProveedorCode == prv, ct)
                            ?? throw new InvalidOperationException(
                                $"Documento :{tdo} {num} Proveedor : {prv} ... no registrado ...");

                        if (esCajaChica)
                        {
                            // Legacy ue_set_btn_cancelar: pagado = total y estado cancelado.
                            doc.PagadoSol = doc.TotalSol;
                            doc.PagadoDol = doc.TotalDol;
                            doc.Estado = EstadoDocumentoCompra.Cancelado;
                            doc.FechaCancelacion = cheque.FechaEmision.Date;
                        }
                        else
                        {
                            // Legacy ue_set_btn_cancelar4x: suma lo pagado; cancelado si cubre el pendiente.
                            var enDolares = ChequeVarioRules.EsDolar(doc.MonedaCode) && doc.TotalDol > 0;
                            if (enDolares ? linea.MontoDol > doc.PendienteDol : linea.MontoSol > doc.PendienteSol)
                            {
                                throw new InvalidOperationException(
                                    $"Monto pagado mayor que monto pendiente del documento {tdo} {num} ... " +
                                    (enDolares ? $"US$ {doc.PendienteDol:0.00}" : $"S/ {doc.PendienteSol:0.00}") + " ...");
                            }

                            ChequeVarioRules.AplicarPagoDocumento(doc, linea.MontoSol, linea.MontoDol, cheque.FechaEmision);
                        }
                    }

                    var asiento = await AsientoChequeVarioGenerator.BuildAsync(_uow, cheque, _settings, ct);
                    cheque.AsientoCancelacionCode = asiento.Codigo;

                    // Legacy com_sp_upd_detraccion_asi (indicador 1): el lote anexado guarda el asiento del cheque.
                    var lotes = await _uow.Contabilidad.Transacciones.Detracciones.Query()
                        .Where(d => d.ChequeCode == code).ToListAsync(ct);
                    foreach (var lote in lotes)
                    {
                        lote.AsientoCode = asiento.Codigo;
                    }

                    await _uow.SaveChangesAsync(ct);
                    return true;
                }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);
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
