using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.SetChequeVarioLineas
{
    /// <summary>
    /// Legacy w_com_reg_det_cheques_varios (itemchanged) + ad_act_cheques_varios:
    ///   - cuenta de 8 dígitos registrada; si la cuenta tiene tipo de anexo el anexo es obligatorio y debe existir;
    ///   - fecha de la línea: no mayor a la fecha del cheque ni a la de proceso, período abierto;
    ///   - cuentas 42/46 con documento (tipo distinto de 00): el documento debe existir para ese proveedor (anexo),
    ///     estar Pendiente, tener asiento de provisión, la cuenta debe ser la por pagar del proveedor (soles o dólares
    ///     según la moneda del documento) y el monto no puede superar el saldo pendiente (en dólares si el documento
    ///     es en dólares);
    ///   - montos: se digita soles o dólares y el otro se calcula con el tipo de cambio venta de la fecha de la línea
    ///     (obligatorio si el cheque o el documento son en dólares); la diferencia de la línea es soles − dólares × TC del
    ///     cheque (solo cheques en dólares);
    ///   - totales del cheque (ad_act_cheques_varios): ver ChequeVarioRules.Totalizar.
    /// </summary>
    public class SetChequeVarioLineasCommandHandler : IRequestHandler<SetChequeVarioLineasCommand, ChequeVarioResponse>
    {
        private readonly IUnitOfWork _uow;

        public SetChequeVarioLineasCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeVarioResponse> Handle(SetChequeVarioLineasCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            var cheque = await _uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .Include(c => c.Lineas)
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

            ChequeVarioRules.EnsureEditable(cheque);
            await ChequeVarioRules.EnsureSinDetraccionesAsync(_uow, cheque.Code, cancellationToken);

            var nuevas = new List<ChequeVarioLinea>();
            var acumuladoDocumento = new Dictionary<string, (decimal Sol, decimal Dol)>();
            var item = 0;

            foreach (var input in request.Lineas)
            {
                item++;
                var etiqueta = $"Línea {item}";

                var cuentaCode = input.CuentaContableCode.Trim();
                var cuenta = await _uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Code == cuentaCode, cancellationToken)
                    ?? throw new InvalidOperationException($"{etiqueta}: Número de Cuenta no Registrada ...");

                if (!cuenta.IsActive)
                {
                    throw new InvalidOperationException($"{etiqueta}: la cuenta {cuentaCode} está inactiva.");
                }

                // Anexo (solo si la cuenta tiene tipo de anexo).
                string? anexoTipo = null;
                string? anexoCode = null;
                var tipoAnexo = (cuenta.TipoAnexoCode ?? string.Empty).Trim();
                if (tipoAnexo.Length == 3)
                {
                    if (string.IsNullOrWhiteSpace(input.AnexoCode))
                    {
                        throw new InvalidOperationException($"{etiqueta}: Ingrese Anexo ...");
                    }

                    anexoCode = input.AnexoCode.Trim().PadLeft(5, '0');
                    anexoTipo = tipoAnexo;
                    var existe = await _uow.Contabilidad.Maestros.Anexos.Query().AsNoTracking()
                        .AnyAsync(a => a.TipoAnexoCode == anexoTipo && a.Code == anexoCode, cancellationToken);
                    if (!existe)
                    {
                        throw new InvalidOperationException($"{etiqueta}: Codigo de Anexo no Registrado ...");
                    }
                }

                // Fecha de la línea.
                var fecha = input.Fecha.Date;
                if (fecha > cheque.FechaEmision.Date)
                {
                    throw new InvalidOperationException($"{etiqueta}: la fecha no puede ser mayor a la fecha del cheque.");
                }

                if (fecha > DateTime.Today)
                {
                    throw new InvalidOperationException($"{etiqueta}: la fecha no puede ser mayor a la fecha de proceso.");
                }

                await ChequeVarioRules.EnsurePeriodOpenAsync(_uow, fecha, cancellationToken);

                var tcLinea = await ChequeVarioRules.ResolverTipoCambioVentaAsync(_uow, fecha, false, cancellationToken);
                var chequeEnDolares = ChequeVarioRules.EsDolar(cheque.MonedaCode);
                var docEnDolares = false;

                var tdo = string.IsNullOrWhiteSpace(input.ComprobantePagoCode)
                    ? ChequeVarioRules.SinDocumento
                    : input.ComprobantePagoCode.Trim();
                var numeroDoc = string.IsNullOrWhiteSpace(input.NumeroDocumento) ? null : input.NumeroDocumento.Trim();
                var proveedor = string.IsNullOrWhiteSpace(input.ProveedorCode) ? null : input.ProveedorCode.Trim();
                string? claveDoc = null;
                decimal docPendienteSol = 0m, docPendienteDol = 0m;

                if (tdo != ChequeVarioRules.SinDocumento && numeroDoc is null)
                {
                    throw new InvalidOperationException($"{etiqueta}: ingrese el número de documento.");
                }

                if (ChequeVarioRules.EsCuentaPorPagar(cuentaCode) && tdo != ChequeVarioRules.SinDocumento)
                {
                    if (anexoCode is null)
                    {
                        throw new InvalidOperationException($"{etiqueta}: ingrese el proveedor como anexo.");
                    }

                    var prv = anexoCode;
                    var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query().AsNoTracking()
                        .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tdo
                                                  && d.NumeroDocumento == numeroDoc
                                                  && d.ProveedorCode == prv, cancellationToken)
                        ?? throw new InvalidOperationException($"{etiqueta}: Documento no registrado en el anexo dado ...");

                    if (doc.Estado != Cepheus.Domain.Contabilidad.Enum.EstadoDocumentoCompra.Pendiente)
                    {
                        throw new InvalidOperationException($"{etiqueta}: Documento no esta Pendiente ... Verificar ...");
                    }

                    if ((doc.AsientoProvisionCode ?? string.Empty).Trim().Length != ChequeVarioRules.AsientoLength)
                    {
                        throw new InvalidOperationException(
                            $"{etiqueta}: Asiento de provision del documento de compra no registrado ... verificar ...");
                    }

                    docEnDolares = ChequeVarioRules.EsDolar(doc.MonedaCode);
                    if (docEnDolares && doc.TotalDol <= 0)
                    {
                        throw new InvalidOperationException(
                            $"{etiqueta}: el documento en dólares no registra su total en US$ ... verificar ...");
                    }

                    var monedaDoc = docEnDolares ? ChequeVarioRules.MonedaDolar : ChequeVarioRules.MonedaBase;
                    var cuentaProveedor = await ProveedorCuentaPorPagarResolver.ResolverAsync(
                        _uow, prv, monedaDoc, cancellationToken);
                    if (cuentaProveedor.Trim() != cuentaCode)
                    {
                        throw new InvalidOperationException(
                            $"{etiqueta}: Cuenta contable no coincide con cuenta del proveedor ... {(docEnDolares ? "DOLARES" : "SOLES")}");
                    }

                    docPendienteSol = doc.PendienteSol;
                    docPendienteDol = doc.PendienteDol;
                    claveDoc = $"{tdo}|{numeroDoc}|{prv}";
                    proveedor = prv;
                }

                // Montos (legacy: lo digitado en soles calcula dólares y viceversa con el TC de la línea).
                if ((chequeEnDolares || docEnDolares) && tcLinea <= 0)
                {
                    throw new InvalidOperationException(
                        $"{etiqueta}: no se registra el tipo de cambio (venta) del {fecha:dd/MM/yyyy}.");
                }

                var montoSol = input.MontoSol;
                var montoDol = input.MontoDol;

                // Documento en dólares y el usuario solo indicó los US$: el importe en soles es el valor en libros del
                // documento (pendiente S/ prorrateado), no US$ × T.C. del cheque; así la diferencia de cambio sale sola.
                if (claveDoc is not null && docEnDolares && montoSol <= 0 && montoDol > 0 && docPendienteDol > 0)
                {
                    var previoDoc = acumuladoDocumento.GetValueOrDefault(claveDoc);
                    var restDol = docPendienteDol - previoDoc.Dol;
                    var restSol = docPendienteSol - previoDoc.Sol;
                    montoSol = montoDol >= restDol
                        ? restSol
                        : Math.Round(montoDol * restSol / restDol, 2, MidpointRounding.AwayFromZero);
                }

                if (montoDol <= 0 && tcLinea > 0)
                {
                    montoDol = Math.Round(montoSol / tcLinea, 2, MidpointRounding.AwayFromZero);
                }
                else if (montoSol <= 0)
                {
                    montoSol = Math.Round(montoDol * tcLinea, 2, MidpointRounding.AwayFromZero);
                }

                if (montoSol <= 0 && montoDol <= 0)
                {
                    throw new InvalidOperationException($"{etiqueta}: el monto debe ser mayor a cero.");
                }

                if (claveDoc is not null)
                {
                    var previo = acumuladoDocumento.GetValueOrDefault(claveDoc);
                    var acum = (Sol: previo.Sol + montoSol, Dol: previo.Dol + montoDol);
                    acumuladoDocumento[claveDoc] = acum;
                    if (docEnDolares ? acum.Dol > docPendienteDol : acum.Sol > docPendienteSol)
                    {
                        throw new InvalidOperationException(
                            $"{etiqueta}: Monto pagado mayor que monto pendiente del documento ... " +
                            (docEnDolares ? $"US$ {docPendienteDol:0.00}" : $"S/ {docPendienteSol:0.00}") + " ...");
                    }
                }

                var cajaChica = string.IsNullOrWhiteSpace(input.CajaChicaCode) ? null : input.CajaChicaCode.Trim();
                if (cajaChica is not null && (proveedor is null || tdo == ChequeVarioRules.SinDocumento))
                {
                    throw new InvalidOperationException(
                        $"{etiqueta}: una línea de caja chica requiere documento y proveedor.");
                }

                var descripcion = (input.Descripcion ?? string.Empty).Trim();
                nuevas.Add(new ChequeVarioLinea
                {
                    ChequeCode = cheque.Code,
                    Item = item,
                    CuentaContableCode = cuentaCode,
                    AnexoTipoCode = anexoTipo,
                    AnexoCode = anexoCode,
                    Descripcion = descripcion.Length == 0 ? cuenta.Name.Trim() : descripcion,
                    Fecha = fecha,
                    MontoSol = montoSol,
                    MontoDol = montoDol,
                    TipoCambio = tcLinea,
                    ComprobantePagoCode = tdo,
                    NumeroDocumento = numeroDoc,
                    ProveedorCode = proveedor,
                    CajaChicaCode = cajaChica
                });
            }

            foreach (var vieja in cheque.Lineas.ToList())
            {
                cheque.Lineas.Remove(vieja);
                _uow.Contabilidad.Transacciones.ChequeVarioLineas.Remove(vieja);
            }

            foreach (var nueva in nuevas)
            {
                cheque.Lineas.Add(nueva);
            }

            ChequeVarioRules.Totalizar(cheque);

            await _uow.SaveChangesAsync(cancellationToken);
            _uow.ClearTracking();

            return (await ChequeVarioMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
