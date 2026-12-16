using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using Cepheus.Domain.Facturacion.Transacciones;
using Cepheus.Domain.Logistica.Maestros;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common
{
    public static class ChequeMixtoRules
    {
        /// <summary>Legacy DCheMixtos.tipo_che: 'C' = documento de compra (va en el detalle del pago), 'V' = documento de venta.</summary>
        public const string TipoVenta = "V";

        /// <summary>Cheques Clientes-Proveedores (Mixtos) y Cheques Clientes comparten documentos de compra y de venta.</summary>
        public static void EnsureTipoMixto(PagoProveedor pago)
        {
            if (pago.Tipo != Cepheus.Domain.Contabilidad.Enum.TipoPagoProveedor.Mixtos
                && pago.Tipo != Cepheus.Domain.Contabilidad.Enum.TipoPagoProveedor.Clientes)
            {
                throw new InvalidOperationException(
                    $"La operación {pago.Code} es de tipo {pago.Tipo} y no se puede gestionar desde esta opción.");
            }
        }

        /// <summary>Legacy dw_1 itemchanged codigo_cli: el proveedor del cheque de cliente es el de su mismo RUC.</summary>
        public static async Task<Proveedor?> ResolveProveedorDeClienteAsync(
            IUnitOfWork uow, string clienteCode, CancellationToken cancellationToken)
        {
            var ruc = await uow.Facturacion.Maestros.Clientes.Query().AsNoTracking()
                .Where(c => c.Code == clienteCode)
                .Select(c => c.DocumentNumber)
                .FirstOrDefaultAsync(cancellationToken);

            ruc = ruc?.Trim();
            if (string.IsNullOrEmpty(ruc))
            {
                return null;
            }

            return await uow.Logistica.Maestros.Proveedores.Query().AsNoTracking()
                .Where(p => p.DocumentNumber == ruc)
                .OrderBy(p => p.Code)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public static readonly string[] TiposDocumentoVenta =
        {
            CobranzaTipoDocumento.Factura,
            CobranzaTipoDocumento.Boleta,
            CobranzaTipoDocumento.NotaCredito,
            CobranzaTipoDocumento.NotaDebito
        };

        /// <summary>
        /// Legacy com_con_documentos_mixtos: los documentos de venta van en negativo (el cliente nos debe, reduce lo que se
        /// paga al proveedor) salvo la nota de crédito, que va en positivo.
        /// </summary>
        public static int Sign(string tipoDocumento)
            => tipoDocumento == CobranzaTipoDocumento.NotaCredito ? 1 : -1;

        /// <summary>
        /// Legacy com_con_documentos_mixtos: el cliente es el de la tabla de clientes cuyo RUC es el del proveedor.
        /// </summary>
        public static async Task<string> ResolveClienteCodeAsync(
            IUnitOfWork uow, Proveedor proveedor, CancellationToken cancellationToken)
        {
            var ruc = proveedor.DocumentNumber?.Trim();
            if (string.IsNullOrEmpty(ruc))
            {
                throw new InvalidOperationException("Número de RUC errado: el proveedor no registra RUC.");
            }

            var cliente = await uow.Facturacion.Maestros.Clientes.Query()
                .AsNoTracking()
                .Where(c => c.DocumentNumber == ruc)
                .OrderBy(c => c.Code)
                .Select(c => c.Code)
                .FirstOrDefaultAsync(cancellationToken);

            return cliente ?? throw new InvalidOperationException(
                $"El proveedor {proveedor.Code} (RUC {ruc}) no está registrado como cliente: " +
                "un cheque Clientes-Proveedores requiere que el mismo RUC exista en ambos maestros.");
        }

        /// <summary>
        /// Las notas de crédito y de débito se identifican por planta y número; el cheque mixto no guarda la planta,
        /// así que se resuelve por número y cliente (con la planta indicada si hay más de una).
        /// </summary>
        public static async Task<string?> ResolvePlantaAsync(
            IUnitOfWork uow, string tipoDocumento, string numero, string clienteCode, string? plantaHint,
            CancellationToken cancellationToken)
        {
            List<string> plantas;
            if (tipoDocumento == CobranzaTipoDocumento.NotaCredito)
            {
                plantas = await uow.Facturacion.Transacciones.NotasCreditoVenta.Query().AsNoTracking()
                    .Where(n => n.Number == numero && n.ClienteCode == clienteCode)
                    .Select(n => n.PlantaCode).ToListAsync(cancellationToken);
            }
            else if (tipoDocumento == CobranzaTipoDocumento.NotaDebito)
            {
                plantas = await uow.Facturacion.Transacciones.NotasDebitoVenta.Query().AsNoTracking()
                    .Where(n => n.Number == numero && n.ClienteCode == clienteCode)
                    .Select(n => n.PlantaCode).ToListAsync(cancellationToken);
            }
            else
            {
                return null;
            }

            plantas = plantas.Select(p => p.Trim()).Distinct().ToList();
            if (plantas.Count <= 1)
            {
                return plantas.FirstOrDefault();
            }

            var hint = plantaHint?.Trim();
            if (!string.IsNullOrEmpty(hint) && plantas.Contains(hint))
            {
                return hint;
            }

            throw new InvalidOperationException(
                $"El documento {tipoDocumento} {numero} existe en más de una planta ({string.Join(", ", plantas)}): indique la planta.");
        }

        /// <summary>
        /// Las filas de venta guardan el banco y el número de cheque en su clave. Si cambian en la cabecera
        /// (edición o liberación del cheque) las filas se vuelven a crear con la clave nueva.
        /// </summary>
        public static async Task ResyncVentaHeaderAsync(
            IUnitOfWork uow, PagoProveedor pago, CancellationToken cancellationToken)
        {
            var numero = (pago.NumeroCheque ?? string.Empty).Trim();
            var repo = uow.Facturacion.Transacciones.ChequesMixtosDocumentos;

            var filas = await repo.Query()
                .Where(r => r.ChequeCode == pago.Code && r.ChequeType == TipoVenta)
                .ToListAsync(cancellationToken);

            foreach (var fila in filas.Where(r => r.ChequeNumber.Trim() != numero || r.BancoCode.Trim() != pago.BancoCode).ToList())
            {
                var copia = new ChequeMixtoDocumento
                {
                    ChequeCode = fila.ChequeCode,
                    ChequeType = fila.ChequeType,
                    ChequeNumber = numero,
                    BancoCode = pago.BancoCode,
                    TypeCode = fila.TypeCode,
                    DocumentNumber = fila.DocumentNumber,
                    ProveedorCode = pago.ProveedorCode,
                    ClienteCode = fila.ClienteCode,
                    DocumentDate = fila.DocumentDate,
                    DocumentDueDate = fila.DocumentDueDate,
                    CurrencyCode = fila.CurrencyCode,
                    DocumentTotalSoles = fila.DocumentTotalSoles,
                    DocumentPendingSoles = fila.DocumentPendingSoles,
                    PaidSoles = fila.PaidSoles,
                    RealPaidSoles = fila.RealPaidSoles,
                    DocumentExchangeRate = fila.DocumentExchangeRate,
                    DifferenceSoles = fila.DifferenceSoles,
                    ProvisionEntryNumber = fila.ProvisionEntryNumber,
                    IsDetraction = fila.IsDetraction,
                    RetentionAmount = fila.RetentionAmount,
                    RetentionBase = fila.RetentionBase
                };

                repo.Remove(fila);
                await repo.AddAsync(copia, cancellationToken);
            }
        }

        /// <summary>
        /// Recalcula saldo y estado de los documentos de venta indicados (legacy ad_actualizadocumentos con acción '1').
        /// Las filas del cheque ya deben estar guardadas.
        /// </summary>
        public static async Task ActualizarDocumentosVentaAsync(
            IUnitOfWork uow, string clienteCode, IEnumerable<(string Tipo, string Numero, string? Planta)> documentos,
            DateTime fecha, CancellationToken cancellationToken)
        {
            foreach (var (tipo, numero, planta) in documentos.Distinct())
            {
                var plantaCode = await ResolvePlantaAsync(uow, tipo, numero, clienteCode, planta, cancellationToken);
                await CobranzaDocumentoService.ActualizarAsync(
                    uow, tipo, plantaCode, numero, clienteCode, null, apply: true, fecha, cancellationToken);
            }
        }
    }
}
