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

            if (cuenta.CurrencyCode.Trim() != MonedaBase)
            {
                throw new InvalidOperationException("La cuenta bancaria debe ser en soles.");
            }

            var planta = Normalize(input.PlantaCode);
            if (!await uow.Comunes.Plantas.Query().AsNoTracking().AnyAsync(p => p.Code == planta, cancellationToken))
            {
                throw new KeyNotFoundException($"Planta {planta} no encontrada.");
            }

            cheque.FechaEmision = fecha;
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
        }
    }
}
