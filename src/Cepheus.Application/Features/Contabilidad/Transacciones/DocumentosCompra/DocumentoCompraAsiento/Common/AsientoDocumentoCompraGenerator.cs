using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Comunes.TiposCambio.Common;
using Cepheus.Application.Features.Contabilidad.Maestros.PeriodosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosNotaIngreso.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraDetalles.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.Common
{
    /// <summary>
    /// Asiento de provisión de un documento de proveedor ya registrado (legacy: botón «Asientos» de
    /// w_com_reg_documentos, que pide año y mes y llama a fc_genasiprocompras; asiento tipo 02), en una transacción:
    ///   1. El documento no puede tener asiento de provisión.
    ///   2. El período del asiento (año y mes elegidos) debe estar abierto y no ser anterior a la recepción del documento.
    ///   3. Se arma el asiento con la plantilla activa de provisión (la misma lógica que usan nota de ingreso y orden de
    ///      servicio: proveedor, IGV, renta, servicio, IGV exterior y una línea por cada línea del documento), se generan
    ///      los destinos y se exige que cuadre.
    ///   4. El código del asiento queda en el documento.
    /// </summary>
    public static class AsientoDocumentoCompraGenerator
    {
        public static Task<DocumentoCompraAsientoResponse> GenerateAsync(
            IUnitOfWork uow, string tipo, string proveedor, string numero, string anio, string mes, CancellationToken ct)
            => uow.ExecuteInTransactionAsync(
                token => GenerateCoreAsync(uow, tipo, proveedor, numero, anio.Trim(), mes.Trim().PadLeft(2, '0'), token),
                IsolationLevel.ReadCommitted,
                ct);

        private static async Task<DocumentoCompraAsientoResponse> GenerateCoreAsync(
            IUnitOfWork uow, string tipo, string proveedor, string numero, string anio, string mes, CancellationToken ct)
        {
            var doc = await uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .Include(d => d.Proveedor)
                .Include(d => d.Detalles)
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tipo && d.ProveedorCode == proveedor && d.NumeroDocumento == numero, ct)
                ?? throw new KeyNotFoundException($"Documento {tipo} {numero} del proveedor {proveedor} no encontrado.");

            if (!string.IsNullOrWhiteSpace(doc.AsientoProvisionCode))
            {
                throw new InvalidOperationException("Documento ya tiene Asiento de provisión ...");
            }

            if (doc.Detalles.Count == 0)
            {
                throw new InvalidOperationException("El documento no tiene líneas.");
            }

            await PeriodoContableRules.EnsureOpenAsync(uow, anio, mes, ct);

            var recepcion = doc.FechaRecepcion.Date;
            if (string.CompareOrdinal(recepcion.Year.ToString("0000") + recepcion.Month.ToString("00"), anio + mes) > 0)
            {
                throw new InvalidOperationException(
                    $"{recepcion:yyyyMM}, mayor que el año y mes de provisión ... {anio}{mes} ...");
            }

            var cuentaPorPagar = await ProveedorCuentaPorPagarResolver.ResolverAsync(uow, doc.ProveedorCode, doc.MonedaCode, ct);

            // Plantilla de provisión: es la misma función del legacy para todos los orígenes.
            var plantilla = await uow.Contabilidad.Maestros.PlantillasAsiento.Query()
                .AsNoTracking()
                .Include(p => p.Lines)
                .Where(p => p.IsActive && (p.Process == ProcesoAsiento.ProvisionOrdenServicio || p.Process == ProcesoAsiento.ProvisionCompraNotaIngreso))
                .OrderBy(p => p.Process == ProcesoAsiento.ProvisionOrdenServicio ? 0 : 1)
                .FirstOrDefaultAsync(ct)
                ?? throw new InvalidOperationException("No existe una plantilla de asiento activa de provisión de compras.");

            var fechaTc = doc.TipoCambioFecha is { } f ? f.ToDateTime(TimeOnly.MinValue) : doc.FechaEmision.Date;
            var tc = await TipoCambioRules.GetVentaAsync(uow, TipoCambioRules.MonedaReferencia, fechaTc, ct);
            if (!tc.HasValue || tc.Value <= 0)
            {
                throw new InvalidOperationException($"Tipo de cambio no registrado para el {fechaTc:dd/MM/yyyy}.");
            }

            var fuente = BuildFuente(doc, cuentaPorPagar);

            await uow.AcquireAppLockAsync(AsientoNumeroGenerator.LockResource(anio, mes, plantilla.TipoAsientoCode), 15000, ct);
            var correlativo = await AsientoNumeroGenerator.NextAsync(uow, anio, mes, plantilla.TipoAsientoCode, ct);

            var asiento = new AsientoContable
            {
                Anio = anio,
                Mes = mes,
                TipoAsientoCode = plantilla.TipoAsientoCode,
                Numero = correlativo,
                Descripcion = doc.Glosa,
                FechaProceso = recepcion,
                TipoCambio = tc.Value,
                Estado = EstadoAsiento.Pendiente,
                Origen = doc.Origen switch
                {
                    OrigenDocumentoCompra.Logistica => OrigenAsiento.Logistica,
                    OrigenDocumentoCompra.CajaChica => OrigenAsiento.CajaChica,
                    _ => OrigenAsiento.Contabilidad
                }
            };

            await AsientoPlantillaMotor.BuildAsync(uow, plantilla, fuente, asiento, ct);
            await AsientoDestinoGenerator.ApplyAsync(uow, asiento, ct);
            AsientoCuadre.EnsureBalanced(asiento);

            await uow.Contabilidad.Transacciones.AsientosContables.AddAsync(asiento, ct);
            doc.AsientoProvisionCode = asiento.Codigo;
            await uow.SaveChangesAsync(ct);

            return new DocumentoCompraAsientoResponse
            {
                ComprobantePagoCode = doc.ComprobantePagoCode,
                ProveedorCode = doc.ProveedorCode,
                NumeroDocumento = doc.NumeroDocumento,
                AsientoCodigo = asiento.Codigo,
                Message = $"Se generó el asiento de provisión {asiento.Codigo}."
            };
        }

        /// <summary>Datos del documento para el motor de plantillas (los usa también el asiento múltiple).</summary>
        public static AsientoFuente BuildFuente(DocumentoCompra doc, string cuentaPorPagar)
        {
            var lineas = doc.Detalles.OrderBy(d => d.ItemNumber).ToList();
            var fuente = new AsientoFuente
            {
                PlantaCode = lineas[0].PlantaCode,
                Glosa = doc.Glosa,
                NumeroDocumento = doc.NumeroDocumento,
                ComprobantePagoCode = doc.ComprobantePagoCode,
                EsNotaCredito = doc.ComprobantePagoCode == AsientoNotaIngresoRules.NotaCreditoComprobanteCode,
                ProveedorCode = doc.ProveedorCode,
                ProveedorNombre = doc.Proveedor?.LegalName,
                CuentaPorPagarCode = cuentaPorPagar,
                Total = doc.TotalSol,
                Igv = doc.IgvSol,
                IgvExterior = doc.IgvExteriorSol,
                Renta = doc.RentaSol,
                Fonavi = doc.FonaviSol,
                NoGravable = doc.NoGravableSol,
                Servicio = doc.ServicioSol,
                Lineas = lineas.Select(d => new AsientoFuenteLinea
                {
                    PlantaCode = d.PlantaCode,
                    Detalle = d.Detalle,
                    CuentaCode = d.CuentaContableCode,
                    AnexoTipoCode = d.AnexoTipoCode,
                    AnexoCode = d.AnexoCode,
                    Parcial = d.ParcialSol
                }).ToList()
            };

            return fuente;
        }
    }
}
