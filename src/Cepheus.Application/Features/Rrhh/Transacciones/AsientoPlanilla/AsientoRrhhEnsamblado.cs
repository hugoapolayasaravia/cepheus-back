using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Maestros.PeriodosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosNotaIngreso.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Maestros;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.AsientoPlanilla
{
    internal sealed record ClaveAsientoRrhh(string Planta, string Cuenta, string AnexoTipo, string Anexo, TipoContabilidad Tipo, bool EsDestino);

    /// <summary>
    /// Parte final común de los asientos de RRHH (planilla y provisión): valida cuentas, anexos, plantas, período y
    /// tipo de cambio, crea las líneas, genera las cuentas de destino y comprueba el cuadre.
    /// </summary>
    internal static class AsientoRrhhEnsamblado
    {
        public static async Task CompletarAsync(
            IUnitOfWork uow, AsientoPlanillaArmado armado, PlantillaAsiento plantilla,
            Dictionary<ClaveAsientoRrhh, (decimal Cargo, decimal Abono)> cargos,
            DateTime fecha, string descripcion, string numero, CancellationToken ct)
        {
            var errores = armado.Errores;

            // Cuentas, anexos y plantas.
            var codigosCuenta = cargos.Keys.Select(k => k.Cuenta).Distinct().ToList();
            var cuentas = (await uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                    .Where(c => codigosCuenta.Contains(c.Code)).ToListAsync(ct))
                .ToDictionary(c => c.Code.Trim());
            var plantasUsadas = cargos.Keys.Select(k => k.Planta).Distinct().ToList();
            var plantas = (await uow.Comunes.Plantas.Query().AsNoTracking()
                    .Where(p => plantasUsadas.Contains(p.Code)).ToListAsync(ct))
                .ToDictionary(p => p.Code.Trim());

            foreach (var cuenta in codigosCuenta.OrderBy(c => c))
            {
                if (!cuentas.TryGetValue(cuenta, out var c)) errores.Add($"La cuenta {cuenta} no está registrada en el plan de cuentas.");
                else if (!c.IsActive) errores.Add($"La cuenta {cuenta} está inactiva.");
                else armado.NombresCuenta[cuenta] = c.Name;
            }
            foreach (var planta in plantasUsadas.OrderBy(p => p))
            {
                if (!plantas.TryGetValue(planta, out var p)) errores.Add($"La planta {planta} no está registrada.");
                else if (!p.IsActive) errores.Add($"La planta {planta} está inactiva.");
            }

            // El anexo solo se informa si la cuenta exige tipo de anexo (mismo criterio que el motor de plantillas).
            var final = new Dictionary<ClaveAsientoRrhh, (decimal Cargo, decimal Abono)>();
            foreach (var (clave, importes) in cargos)
            {
                var tipoAnexo = cuentas.TryGetValue(clave.Cuenta, out var c) ? (c.TipoAnexoCode ?? string.Empty).Trim() : string.Empty;
                var nueva = tipoAnexo.Length == 3 && clave.Anexo.Length > 0
                    ? clave with { AnexoTipo = tipoAnexo }
                    : clave with { AnexoTipo = string.Empty, Anexo = string.Empty };
                if (tipoAnexo.Length == 3 && clave.Anexo.Length == 0)
                {
                    errores.Add($"La cuenta {clave.Cuenta} exige anexo y el concepto no lo tiene.");
                }
                final.TryGetValue(nueva, out var actual);
                final[nueva] = (actual.Cargo + importes.Cargo, actual.Abono + importes.Abono);
            }

            foreach (var (tipoAnexo, anexo) in final.Keys.Where(k => k.Anexo.Length > 0)
                         .Select(k => (k.AnexoTipo, k.Anexo)).Distinct().ToList())
            {
                var registro = await uow.Contabilidad.Maestros.Anexos.Query().AsNoTracking()
                    .FirstOrDefaultAsync(a => a.TipoAnexoCode == tipoAnexo && a.Code == anexo, ct);
                if (registro is null)
                {
                    errores.Add($"El anexo {anexo} no está registrado en el tipo de anexo {tipoAnexo}.");
                }
                else if (final.Keys.Any(k => k.Anexo == anexo && k.AnexoTipo == tipoAnexo && k.Cuenta.StartsWith('9')
                             && cuentas.TryGetValue(k.Cuenta, out var c)
                             && ((c.LinkAccount1Code ?? string.Empty).Trim().Length != 8 || (c.LinkAccount2Code ?? string.Empty).Trim().Length != 8))
                         && ((registro.LinkAccount1Code ?? string.Empty).Trim().Length != 8 || (registro.LinkAccount2Code ?? string.Empty).Trim().Length != 8))
                {
                    errores.Add($"El anexo {anexo} del tipo {tipoAnexo} no tiene cuentas de enlace (destino).");
                }
            }

            var anio = fecha.Year.ToString("0000");
            var mes = fecha.Month.ToString("00");
            try
            {
                await PeriodoContableRules.EnsureOpenAsync(uow, anio, mes, ct);
            }
            catch (InvalidOperationException ex)
            {
                errores.Add(ex.Message);
            }

            var dia = DateOnly.FromDateTime(fecha);
            var venta = await uow.Comunes.TiposCambio.Query().AsNoTracking()
                .Where(t => t.MonedaCode == "USD" && t.Date == dia)
                .Select(t => (decimal?)t.SellRate)
                .FirstOrDefaultAsync(ct) ?? 0m;
            if (venta <= 0) errores.Add($"No hay tipo de cambio del dólar registrado para el {fecha:dd/MM/yyyy}.");

            var asiento = new AsientoContable
            {
                Anio = anio,
                Mes = mes,
                TipoAsientoCode = plantilla.TipoAsientoCode,
                Numero = numero,
                Descripcion = AsientoNotaIngresoRules.Truncate(descripcion, 500),
                FechaProceso = fecha,
                TipoCambio = venta,
                Estado = EstadoAsiento.Pendiente,
                Origen = OrigenAsiento.Planilla
            };

            var item = 0;
            foreach (var (clave, importes) in final
                         .OrderBy(x => x.Key.Planta, StringComparer.Ordinal)
                         .ThenBy(x => x.Key.Cuenta, StringComparer.Ordinal)
                         .ThenBy(x => x.Key.Anexo, StringComparer.Ordinal))
            {
                asiento.Detalles.Add(new AsientoContableDetalle
                {
                    Anio = anio,
                    Mes = mes,
                    TipoAsientoCode = plantilla.TipoAsientoCode,
                    Numero = numero,
                    ItemNumber = ++item,
                    PlantaCode = clave.Planta,
                    EsDestino = clave.EsDestino,
                    Descripcion = AsientoNotaIngresoRules.Truncate(descripcion, AsientoNotaIngresoRules.DescripcionLineaMax),
                    CuentaContableCode = clave.Cuenta,
                    AnexoTipoCode = clave.Anexo.Length > 0 ? clave.AnexoTipo : null,
                    AnexoCode = clave.Anexo.Length > 0 ? clave.Anexo : null,
                    CargoSol = importes.Cargo,
                    AbonoSol = importes.Abono,
                    TipoContabilidad = clave.Tipo,
                    PlantaEjecutoraCode = clave.Planta
                });
            }

            if (errores.Count == 0)
            {
                try
                {
                    await AsientoDestinoGenerator.ApplyAsync(uow, asiento, ct);
                    foreach (var codigo in asiento.Detalles.Select(d => d.CuentaContableCode).Distinct().ToList())
                    {
                        if (armado.NombresCuenta.ContainsKey(codigo)) continue;
                        armado.NombresCuenta[codigo] = await uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                            .Where(c => c.Code == codigo).Select(c => c.Name).FirstOrDefaultAsync(ct) ?? string.Empty;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    errores.Add(ex.Message);
                }
            }

            AsientoCuadre.Totalize(asiento);
            if (errores.Count == 0 && asiento.TotalCargosSol != asiento.TotalAbonosSol)
            {
                errores.Add($"El asiento no cuadra: Debe {asiento.TotalCargosSol:N2} y Haber {asiento.TotalAbonosSol:N2}.");
            }

            armado.Asiento = asiento;
        }
    }
}
