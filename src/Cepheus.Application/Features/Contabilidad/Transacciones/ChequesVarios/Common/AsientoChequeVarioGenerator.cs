using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosNotaIngreso.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Maestros;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesVarios.Common
{
    /// <summary>
    /// Asiento de cancelación del cheque vario (legacy fc_genasicanprvvar + co_genera_destino).
    ///   - Descripción del asiento "CANCELA PROVEEDORES {código}", fecha de proceso = fecha del cheque,
    ///     origen Logística, estado Pendiente; el tipo de asiento es el de la cancelación (plantilla activa del
    ///     proceso CancelacionProveedor, legacy gs_tipocancelacion).
    ///   - Una línea al debe por cada línea del cheque (cuenta, anexo si la cuenta lo exige, documento, planta).
    ///   - Una línea al haber en la cuenta contable de la cuenta bancaria por el total; el documento es el número de cheque.
    /// </summary>
    public static class AsientoChequeVarioGenerator
    {
        public static async Task<AsientoContable> BuildAsync(
            IUnitOfWork uow, ChequeVario cheque, CancellationToken cancellationToken)
        {
            var plantilla = await uow.Contabilidad.Maestros.PlantillasAsiento.Query()
                .AsNoTracking()
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => p.Process == ProcesoAsiento.CancelacionProveedor && p.IsActive, cancellationToken)
                ?? throw new InvalidOperationException(
                    $"No existe una plantilla de asiento activa para el proceso {ProcesoAsiento.CancelacionProveedor}.");

            var lineaTotal = plantilla.Lines.FirstOrDefault(l => l.Concept == ConceptoAsiento.PagoTotal)
                ?? throw new InvalidOperationException("La plantilla de cancelación no define la línea de total a pagar.");

            var anio = cheque.FechaEmision.Year.ToString("0000");
            var mes = cheque.FechaEmision.Month.ToString("00");

            await uow.AcquireAppLockAsync(
                AsientoNumeroGenerator.LockResource(anio, mes, plantilla.TipoAsientoCode), 15000, cancellationToken);
            var numero = await AsientoNumeroGenerator.NextAsync(uow, anio, mes, plantilla.TipoAsientoCode, cancellationToken);

            var asiento = new AsientoContable
            {
                Anio = anio,
                Mes = mes,
                TipoAsientoCode = plantilla.TipoAsientoCode,
                Numero = numero,
                Descripcion = $"CANCELA PROVEEDORES {cheque.Code}",
                FechaProceso = cheque.FechaEmision.Date,
                TipoCambio = 1m,
                Estado = EstadoAsiento.Pendiente,
                Origen = OrigenAsiento.Logistica
            };

            var cuentasCode = cheque.Lineas.Select(l => l.CuentaContableCode)
                .Append(cheque.CuentaContableCode.Trim()).Distinct().ToList();
            var cuentas = await uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                .Where(c => cuentasCode.Contains(c.Code))
                .ToDictionaryAsync(c => c.Code, cancellationToken);

            var item = 0;
            foreach (var linea in cheque.Lineas.OrderBy(l => l.Item))
            {
                if (linea.CuentaContableCode.Trim().Length != 8)
                {
                    throw new InvalidOperationException(
                        $"Cuenta {linea.CuentaContableCode} de la línea {linea.Item} errada ... Reintente ...");
                }

                if (!cuentas.ContainsKey(linea.CuentaContableCode))
                {
                    throw new InvalidOperationException($"Cuenta {linea.CuentaContableCode} no registrada ... Reintente ...");
                }

                asiento.Detalles.Add(NuevaLinea(
                    asiento, ++item, lineaTotal, NaturalezaAsiento.Debe, linea.MontoSol, cheque.PlantaCode,
                    linea.CuentaContableCode, linea.AnexoTipoCode, linea.AnexoCode,
                    AsientoNotaIngresoRules.Truncate(linea.Descripcion, AsientoNotaIngresoRules.DescripcionLineaMax),
                    linea.NumeroDocumento,
                    linea.ComprobantePagoCode == ChequeVarioRules.SinDocumento ? null : linea.ComprobantePagoCode));
            }

            var cuentaBanco = cheque.CuentaContableCode.Trim();
            if (cuentaBanco.Length != 8 || !cuentas.ContainsKey(cuentaBanco))
            {
                throw new InvalidOperationException(
                    $"Cuenta y Banco {cheque.BancoCode} {cheque.CuentaBancariaNumero} no registra cuenta ... Reintente ...");
            }

            var glosa = string.IsNullOrWhiteSpace(cheque.PagarA) ? cheque.Glosa : cheque.PagarA;
            asiento.Detalles.Add(NuevaLinea(
                asiento, ++item, lineaTotal, NaturalezaAsiento.Haber, cheque.TotalSol, cheque.PlantaCode,
                cuentaBanco, null, null,
                AsientoNotaIngresoRules.Truncate(glosa, AsientoNotaIngresoRules.DescripcionLineaMax),
                string.IsNullOrWhiteSpace(cheque.NumeroCheque) ? null : cheque.NumeroCheque.Trim(), null));

            AsientoCuadre.Totalize(asiento);
            await AsientoDestinoGenerator.ApplyAsync(uow, asiento, cancellationToken);
            AsientoCuadre.EnsureBalanced(asiento);

            await uow.Contabilidad.Transacciones.AsientosContables.AddAsync(asiento, cancellationToken);
            return asiento;
        }

        private static AsientoContableDetalle NuevaLinea(
            AsientoContable asiento, int item, PlantillaAsientoLinea tl, NaturalezaAsiento naturaleza, decimal importe,
            string plantaCode, string cuentaCode, string? anexoTipo, string? anexoCode,
            string descripcion, string? numeroDocumento, string? comprobantePagoCode)
            => new()
            {
                Anio = asiento.Anio,
                Mes = asiento.Mes,
                TipoAsientoCode = asiento.TipoAsientoCode,
                Numero = asiento.Numero,
                ItemNumber = item,
                PlantaCode = plantaCode,
                EsDestino = false,
                Descripcion = descripcion,
                CuentaContableCode = cuentaCode,
                AnexoTipoCode = anexoTipo,
                AnexoCode = anexoCode,
                NumeroDocumento = string.IsNullOrWhiteSpace(numeroDocumento) ? null : numeroDocumento.Trim(),
                CargoSol = naturaleza == NaturalezaAsiento.Debe ? importe : 0m,
                AbonoSol = naturaleza == NaturalezaAsiento.Haber ? importe : 0m,
                TipoContabilidad = tl.AccountingType,
                PlantaEjecutoraCode = plantaCode,
                ComprobantePagoCode = comprobantePagoCode
            };
    }
}
