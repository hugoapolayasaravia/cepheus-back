using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Maestros.PeriodosContables.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common
{
    public static class ChequeVarioRules
    {
        public const string MonedaBase = "PEN";
        public const string MonedaDolar = "USD";
        public static bool EsDolar(string? monedaCode) => (monedaCode ?? string.Empty).Trim() == MonedaDolar;
        public const int CodeLength = 10;
        public const int AsientoLength = 13;

        /// <summary>NroControl_che '*' = operación sin cheque físico (no consume la chequera).</summary>
        public const string SinCheque = "*";

        /// <summary>Código de comprobante que indica "sin documento" en la línea (legacy codigo_tdo = '00').</summary>
        public const string SinDocumento = "00";

        public static string Normalize(string value) => value.Trim().ToUpperInvariant();

        /// <summary>Legacy: cuentas 42 y 46 exigen el documento de compra del proveedor (anexo).</summary>
        public static bool EsCuentaPorPagar(string cuentaCode)
            => cuentaCode.StartsWith("42") || cuentaCode.StartsWith("46");

        public static Task EnsurePeriodOpenAsync(IUnitOfWork uow, DateTime date, CancellationToken cancellationToken)
            => PeriodoContableRules.EnsureOpenAsync(
                uow, date.Year.ToString("0000"), date.Month.ToString("00"), cancellationToken);

        /// <summary>
        /// Tipo de cambio VENTA del dólar (comun.TiposCambio es por moneda y fecha) del día (legacy fg_cambio(fecha,'V')). Con requerido = true falla si no está registrado;
        /// si no, devuelve 0.
        /// </summary>
        public static async Task<decimal> ResolverTipoCambioVentaAsync(
            IUnitOfWork uow, DateTime fecha, bool requerido, CancellationToken cancellationToken)
        {
            var date = DateOnly.FromDateTime(fecha);
            var tc = await uow.Comunes.TiposCambio.Query().AsNoTracking()
                .Where(x => x.MonedaCode == MonedaDolar && x.Date == date).Select(x => x.SellRate).FirstOrDefaultAsync(cancellationToken);
            if (tc <= 0 && requerido)
            {
                throw new InvalidOperationException(
                    $"No se registra el tipo de cambio (venta) del {fecha:dd/MM/yyyy}.");
            }

            return tc > 0 ? tc : 0m;
        }

        /// <summary>
        /// Legacy w_com_reg_det_cheques_varios (diferencia) + ad_act_cheques_varios (totales del cheque):
        ///   diferencia de la línea = 0 si el cheque es en soles; si no, soles − round(dólares × TC del cheque, 2).
        ///   cheque en dólares: TotalDol = Σ dólares; TotalSol = round(TotalDol × TC del cheque, 2).
        ///   cheque en soles:   TotalSol = Σ soles;   TotalDol = Σ dólares.
        /// </summary>
        public static void Totalizar(ChequeVario cheque)
        {
            var dolares = EsDolar(cheque.MonedaCode);
            foreach (var l in cheque.Lineas)
            {
                l.DiferenciaSol = dolares
                    ? l.MontoSol - Math.Round(l.MontoDol * cheque.TipoCambio, 2, MidpointRounding.AwayFromZero)
                    : 0m;
            }

            cheque.TotalDol = cheque.Lineas.Sum(l => l.MontoDol);
            cheque.TotalSol = dolares
                ? Math.Round(cheque.TotalDol * cheque.TipoCambio, 2, MidpointRounding.AwayFromZero)
                : cheque.Lineas.Sum(l => l.MontoSol);
        }

        /// <summary>
        /// Legacy ue_set_btn_cancelar4x (y su reverso al anular el asiento): suma (o resta, con deltas negativos) lo pagado
        /// del documento en soles y dólares. El documento queda Cancelado cuando su pendiente (en dólares si el documento
        /// es en dólares, en soles si no) llega a cero; si no, Pendiente.
        /// </summary>
        public static void AplicarPagoDocumento(DocumentoCompra doc, decimal deltaSol, decimal deltaDol, DateTime fecha)
        {
            doc.PagadoSol = Math.Max(0m, doc.PagadoSol + deltaSol);

            var enDolares = EsDolar(doc.MonedaCode) && doc.TotalDol > 0;
            if (EsDolar(doc.MonedaCode))
            {
                doc.PagadoDol = Math.Max(0m, doc.PagadoDol + deltaDol);
            }

            var pendiente = enDolares ? doc.TotalDol - doc.PagadoDol : doc.TotalSol - doc.PagadoSol;
            if (pendiente <= 0)
            {
                doc.Estado = EstadoDocumentoCompra.Cancelado;
                doc.FechaCancelacion = fecha.Date;
            }
            else
            {
                doc.Estado = EstadoDocumentoCompra.Pendiente;
                doc.FechaCancelacion = null;
            }
        }

        /// <summary>Legacy mod_dw / ue_ins_lin_det: con asiento generado o anulado no se modifica.</summary>
        public static void EnsureEditable(ChequeVario cheque)
        {
            if (cheque.Estado != EstadoPagoProveedor.Pendiente)
            {
                throw new InvalidOperationException(
                    $"El cheque {cheque.Code} está en estado '{cheque.Estado}' y ya no admite cambios.");
            }

            if (!string.IsNullOrWhiteSpace(cheque.AsientoCancelacionCode))
            {
                throw new InvalidOperationException(
                    $"El asiento de cancelación {cheque.AsientoCancelacionCode.Trim()} ya fue generado.");
            }
        }

        /// <summary>
        /// Legacy ue_mod_lin_det: un cheque anexado a una detracción de adquiriente no modifica sus líneas
        /// ("Registro no puede ser modificado"); primero se quita la anexión.
        /// </summary>
        public static async Task EnsureSinDetraccionesAsync(IUnitOfWork uow, string chequeCode, CancellationToken cancellationToken)
        {
            var lote = await uow.Contabilidad.Transacciones.Detracciones.Query().AsNoTracking()
                .Where(d => d.ChequeCode == chequeCode)
                .Select(d => d.Year + " " + d.Period + " " + d.LotNumber)
                .FirstOrDefaultAsync(cancellationToken);
            if (lote is not null)
            {
                throw new InvalidOperationException(
                    $"Esta operación está anexada a la detracción nro. {lote}. Registro no puede ser modificado. " +
                    "Para cambiarlo quite primero la anexión de detracciones.");
            }
        }

        /// <summary>Legacy: correlativo de Codigo_che (max + 1, 10 dígitos).</summary>
        public static async Task<string> NextCodeAsync(IUnitOfWork uow, CancellationToken cancellationToken)
        {
            var last = await uow.Contabilidad.Transacciones.ChequesVarios.Query()
                .AsNoTracking()
                .OrderByDescending(p => p.Code)
                .Select(p => p.Code)
                .FirstOrDefaultAsync(cancellationToken);

            long max = 0;
            if (last is not null && long.TryParse(last, out var parsed))
            {
                max = parsed;
            }

            var next = max + 1;
            if (next > 9_999_999_999L)
            {
                throw new InvalidOperationException(
                    "No hay códigos disponibles para Cheques Varios: se alcanzó el máximo de 10 dígitos.");
            }

            return next.ToString().PadLeft(CodeLength, '0');
        }

        /// <summary>
        /// Legacy dw_1::itemchanged (numcheque_che, solo en alta): el número de cheque no puede repetirse para el mismo
        /// banco y cuenta. El legacy lo busca en RCheCompras (pagos a proveedores y cheques varios); un cheque anulado
        /// sin liberar conserva su número y sigue bloqueándolo. Con control "*" (sin cheque físico) no se valida.
        /// </summary>
        public static async Task EnsureNumeroDisponibleAsync(
            IUnitOfWork uow, string bancoCode, string cuentaNumero, string? numeroCheque, string numeroControl,
            CancellationToken cancellationToken)
        {
            var numero = (numeroCheque ?? string.Empty).Trim();
            // En la práctica del legacy se repiten referencias de texto (RSR, C.TRAVEL, TELECRE...) y ceros:
            // solo se valida el número de cheque físico (10 dígitos, no todo ceros).
            if (numeroControl.Trim() == SinCheque
                || numero.Length != CodeLength
                || !numero.All(char.IsDigit)
                || numero.All(c => c == '0'))
            {
                return;
            }
            var banco = Normalize(bancoCode);
            var cuenta = cuentaNumero.Trim();
            var enVarios = await uow.Contabilidad.Transacciones.ChequesVarios.Query().AsNoTracking()
                .AnyAsync(c => c.BancoCode == banco && c.CuentaBancariaNumero == cuenta && c.NumeroCheque == numero,
                    cancellationToken);
            var enPagos = !enVarios && await uow.Contabilidad.Transacciones.PagosProveedor.Query().AsNoTracking()
                .AnyAsync(p => p.BancoCode == banco && p.CuentaBancariaNumero == cuenta && p.NumeroCheque == numero,
                    cancellationToken);
            if (enVarios || enPagos)
            {
                throw new InvalidOperationException("Cheque ya se encuentra Registrado ...");
            }
        }

        /// <summary>
        /// Valida y aplica la cabecera (legacy ue_set_btn_grb_data). Actualiza el último cheque usado de la
        /// cuenta bancaria (RCtaBancos.cheactual_cta) cuando es cheque físico.
        /// </summary>
        public static async Task ApplyCabeceraAsync(
            IUnitOfWork uow, ChequeVario cheque, IChequeVarioCabecera input, CancellationToken cancellationToken)
        {
            var fecha = input.FechaEmision.Date;
            await EnsurePeriodOpenAsync(uow, fecha, cancellationToken);

            if (fecha > DateTime.Today)
            {
                throw new InvalidOperationException("La fecha no puede ser mayor a la fecha de proceso.");
            }

            var banco = Normalize(input.BancoCode);
            var numeroCuenta = input.CuentaBancariaNumero.Trim();

            var cuenta = await uow.Contabilidad.Maestros.CuentasBancarias.Query()
                .FirstOrDefaultAsync(c => c.BankCode == banco && c.AccountNumber == numeroCuenta, cancellationToken)
                ?? throw new KeyNotFoundException($"Cuenta bancaria {banco}/{numeroCuenta} no encontrada.");

            if (!cuenta.IsActive)
            {
                throw new InvalidOperationException("La cuenta bancaria está inactiva.");
            }

            var moneda = Normalize(input.MonedaCode ?? string.Empty);
            if (moneda != MonedaBase && moneda != MonedaDolar)
            {
                throw new InvalidOperationException("Moneda errada.");
            }

            if (cuenta.CurrencyCode.Trim() != moneda)
            {
                throw new InvalidOperationException(
                    moneda == MonedaDolar ? "La cuenta bancaria debe ser en dólares." : "La cuenta bancaria debe ser en soles.");
            }

            if (moneda != cheque.MonedaCode.Trim() && cheque.Lineas.Count > 0)
            {
                throw new InvalidOperationException("No se puede cambiar la moneda de un cheque con líneas registradas.");
            }

            // Legacy: el tipo de cambio del cheque es el de venta de la fecha de emisión y es obligatorio en dólares.
            var tipoCambio = moneda == MonedaDolar
                ? await ResolverTipoCambioVentaAsync(uow, fecha, true, cancellationToken)
                : 1m;

            var planta = Normalize(input.PlantaCode);
            if (!await uow.Comunes.Plantas.Query().AsNoTracking().AnyAsync(p => p.Code == planta, cancellationToken))
            {
                throw new KeyNotFoundException($"Planta {planta} no encontrada.");
            }

            cheque.FechaEmision = fecha;
            cheque.MonedaCode = moneda;
            cheque.TipoCambio = tipoCambio;
            cheque.BancoCode = banco;
            cheque.CuentaBancariaNumero = numeroCuenta;
            cheque.CuentaContableCode = cuenta.AccountCode;
            cheque.NumeroCheque = (input.NumeroCheque ?? string.Empty).Trim();
            cheque.NumeroControl = input.NumeroControl.Trim();
            cheque.PlantaCode = planta;
            cheque.Glosa = (input.Glosa ?? string.Empty).Trim();

            var pagarA = (input.PagarA ?? string.Empty).Trim();
            cheque.PagarA = pagarA.Length > 150 ? pagarA[..150] : pagarA;

            if (cheque.NumeroControl != SinCheque)
            {
                cuenta.CheckCurrent = cheque.NumeroCheque;
            }

            // Si cambió la fecha (y con ella el TC), se recalculan diferencias y totales de las líneas existentes.
            if (cheque.Lineas.Count > 0)
            {
                Totalizar(cheque);
            }
        }
    }
}
