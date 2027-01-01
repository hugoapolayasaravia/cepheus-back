using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Application.Features.Rrhh.Transacciones.AsientoPlanilla;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Maestros;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.ProvisionBeneficios
{
    public record GetAsientoProvisionQuery(int Year, string Month, string TipoTrabajadorCode) : IRequest<AsientoPlanillaResponse>;

    public record GenerarAsientoProvisionCommand(int Year, string Month, string TipoTrabajadorCode) : IRequest<AsientoPlanillaResponse>;

    public record AnularAsientoProvisionCommand(int Year, string Month, string TipoTrabajadorCode) : IRequest<Unit>;

    /// <summary>
    /// Arma el asiento de la provisión con la plantilla activa del proceso ProvisionBeneficios: gasto en la distribución
    /// del trabajador (con el anexo de la fórmula) y por pagar en la cuenta de la fórmula. No graba nada.
    /// </summary>
    internal static class AsientoProvisionBuilder
    {
        public static async Task<AsientoPlanillaArmado> BuildAsync(
            IUnitOfWork uow, int year, string monthCode, string tipoTrabajadorCode, string numero, CancellationToken ct)
        {
            var armado = new AsientoPlanillaArmado();
            var errores = armado.Errores;
            var (periodo, tipo) = await ProvisionComun.PeriodoAsync(uow, year, monthCode, tipoTrabajadorCode, ct);
            var month = periodo.Code;

            var provision = await uow.Rrhh.Transacciones.ProvisionesBeneficios.Query().AsNoTracking()
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.Year == year && p.Month == month && p.TipoTrabajadorCode == tipo, ct);
            armado.Personas = provision?.Detalles.Count ?? 0;
            if (provision is null || provision.Detalles.Count == 0)
            {
                errores.Add("No hay provisión calculada para ese mes y tipo de trabajador.");
                return armado;
            }

            var plantilla = await uow.Contabilidad.Maestros.PlantillasAsiento.Query().AsNoTracking()
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => p.Process == ProcesoAsiento.ProvisionBeneficios && p.IsActive, ct);
            if (plantilla is null)
            {
                errores.Add("No existe una plantilla de asiento activa para el proceso ProvisionBeneficios.");
                return armado;
            }

            var plantaFija = (plantilla.PlantaCode ?? string.Empty).Trim();
            if (plantaFija.Length == 0) errores.Add($"La plantilla {plantilla.Code} no tiene planta.");

            PlantillaAsientoLinea? Linea(ConceptoAsiento concepto)
            {
                var lineas = plantilla.Lines.Where(l => l.Concept == concepto).ToList();
                var linea = lineas.FirstOrDefault(l => string.Equals(l.WorkerTypeCode?.Trim(), tipo, StringComparison.OrdinalIgnoreCase))
                            ?? lineas.FirstOrDefault(l => string.IsNullOrWhiteSpace(l.WorkerTypeCode));
                if (linea is null) errores.Add($"La plantilla {plantilla.Code} no tiene línea {concepto} para el tipo de trabajador {tipo}.");
                return linea;
            }

            var gasto = Linea(ConceptoAsiento.BeneficioGasto);
            var porPagar = Linea(ConceptoAsiento.BeneficioPorPagar);
            if (errores.Count > 0) return armado;

            var formulas = await ProvisionCalculo.FormulasAsync(uow, tipo, ct);

            var codigos = provision.Detalles.Select(d => d.TrabajadorCode).ToList();
            var distribucion = (await uow.Rrhh.Maestros.TrabajadorContables.Query().AsNoTracking()
                    .Where(d => codigos.Contains(d.TrabajadorCode) && d.IsActive && d.Porcentaje > 0)
                    .ToListAsync(ct))
                .GroupBy(d => d.TrabajadorCode.Trim())
                .ToDictionary(g => g.Key, g => g.OrderBy(d => d.NumeroItem).ToList());

            var cargos = new Dictionary<ClaveAsientoRrhh, (decimal Cargo, decimal Abono)>();

            void Sumar(PlantillaAsientoLinea tl, string planta, string cuenta, string anexo, decimal importe)
            {
                var clave = new ClaveAsientoRrhh(planta, cuenta, string.Empty,
                    tl.AnnexSource == OrigenAnexoAsiento.ConceptoTrabajador ? anexo : string.Empty,
                    tl.AccountingType, tl.IsDestination);
                cargos.TryGetValue(clave, out var actual);
                cargos[clave] = tl.Nature == NaturalezaAsiento.Debe
                    ? (actual.Cargo + importe, actual.Abono)
                    : (actual.Cargo, actual.Abono + importe);
            }

            var sinDistribucion = new List<string>();
            var sinCuenta = new SortedSet<string>(StringComparer.Ordinal);

            foreach (var persona in provision.Detalles.OrderBy(d => d.TrabajadorCode))
            {
                var codigo = persona.TrabajadorCode.Trim();
                if (!distribucion.TryGetValue(codigo, out var partes)
                    || Math.Abs(partes.Sum(d => d.Porcentaje) - 100m) > 0.001m
                    || partes.Any(d => (d.CuentaContable ?? string.Empty).Trim().Length == 0 || string.IsNullOrWhiteSpace(d.PlantaCode)))
                {
                    sinDistribucion.Add(codigo);
                    continue;
                }

                foreach (var formula in formulas)
                {
                    var monto = formula.Beneficio switch
                    {
                        Beneficio.Cts => persona.Cts,
                        Beneficio.Vacaciones => persona.Vacaciones,
                        _ => persona.Gratificacion
                    };
                    if (monto == 0) continue;

                    var cuentaFormula = (formula.Formula.AccountCode ?? string.Empty).Trim();
                    var anexo = (formula.Formula.AnnexCode ?? string.Empty).Trim();

                    foreach (var parte in partes)
                    {
                        var importe = Math.Round(monto * parte.Porcentaje / 100m, 2, MidpointRounding.AwayFromZero);
                        if (importe == 0) continue;

                        (string Cuenta, string Planta)? Resolver(PlantillaAsientoLinea tl)
                        {
                            if (tl.AccountSource == OrigenCuentaAsiento.DistribucionTrabajador)
                                return (parte.CuentaContable!.Trim(), parte.PlantaCode!.Trim());
                            if (tl.AccountSource == OrigenCuentaAsiento.Fija) return ((tl.AccountCode ?? string.Empty).Trim(), plantaFija);
                            if (cuentaFormula.Length == 8) return (cuentaFormula, plantaFija);
                            sinCuenta.Add(formula.Formula.Code);
                            return null;
                        }

                        var dg = Resolver(gasto!);
                        var dp = Resolver(porPagar!);
                        if (dg is null || dp is null) continue;
                        Sumar(gasto!, dg.Value.Planta, dg.Value.Cuenta, anexo, importe);
                        Sumar(porPagar!, dp.Value.Planta, dp.Value.Cuenta, anexo, importe);
                    }
                }
            }

            if (sinDistribucion.Count > 0)
            {
                errores.Add($"Trabajadores sin distribución contable completa (cuenta, planta y 100%): {sinDistribucion.Count} — "
                            + string.Join(", ", sinDistribucion.Take(20)) + (sinDistribucion.Count > 20 ? "…" : string.Empty));
            }
            foreach (var formula in sinCuenta)
            {
                errores.Add($"La fórmula de provisión {formula} no tiene cuenta contable.");
            }

            if (cargos.Count == 0)
            {
                if (errores.Count == 0) errores.Add("La provisión no tiene importes para generar el asiento.");
                return armado;
            }

            var tipoNombre = await uow.Rrhh.Catalogos.TiposTrabajador.Query().AsNoTracking()
                .Where(t => t.Code == tipo).Select(t => t.Name).FirstOrDefaultAsync(ct) ?? tipo;
            var descripcion = $"PROV. BENEFICIOS SOCIALES {tipoNombre.Trim().ToUpperInvariant()} {month} - {year}";

            await AsientoRrhhEnsamblado.CompletarAsync(
                uow, armado, plantilla, cargos, periodo.EndDate.Date, descripcion, numero, ct);
            return armado;
        }
    }

    public class GetAsientoProvisionQueryHandler : IRequestHandler<GetAsientoProvisionQuery, AsientoPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetAsientoProvisionQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<AsientoPlanillaResponse> Handle(GetAsientoProvisionQuery request, CancellationToken cancellationToken)
        {
            var tipoCodigo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpperInvariant();
            var provision = await ProvisionComun.BuscarAsync(_uow, request.Year, request.Month.Trim(), tipoCodigo, cancellationToken);
            var codigo = provision?.AsientoContable?.Trim();

            if (!string.IsNullOrEmpty(codigo))
            {
                var (anio, mes, tipo, numero) = AsientoContableRules.ParseCodigo(codigo);
                var asiento = await _uow.Contabilidad.Transacciones.AsientosContables.Query().AsNoTracking()
                    .Include(a => a.Detalles)
                    .FirstOrDefaultAsync(
                        a => a.Anio == anio && a.Mes == mes && a.TipoAsientoCode == tipo && a.Numero == numero,
                        cancellationToken)
                    ?? throw new KeyNotFoundException($"Asiento {codigo} no encontrado.");

                var cuentas = asiento.Detalles.Select(d => d.CuentaContableCode).Distinct().ToList();
                var nombres = (await _uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                        .Where(c => cuentas.Contains(c.Code)).ToListAsync(cancellationToken))
                    .ToDictionary(c => c.Code.Trim(), c => c.Name);

                var id = provision!.Id;
                var personas = await _uow.Rrhh.Transacciones.ProvisionesBeneficiosDetalle.Query()
                    .CountAsync(d => d.ProvisionBeneficioId == id, cancellationToken);

                return AsientoPlanillaComun.Respuesta(asiento, codigo, true, personas, nombres, new List<string>());
            }

            var armado = await AsientoProvisionBuilder.BuildAsync(
                _uow, request.Year, request.Month, request.TipoTrabajadorCode, "00000", cancellationToken);

            return AsientoPlanillaComun.Respuesta(
                armado.Asiento, null, true, armado.Personas, armado.NombresCuenta, armado.Errores);
        }
    }

    public class GenerarAsientoProvisionCommandHandler : IRequestHandler<GenerarAsientoProvisionCommand, AsientoPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GenerarAsientoProvisionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<AsientoPlanillaResponse> Handle(GenerarAsientoProvisionCommand request, CancellationToken cancellationToken)
            => _uow.ExecuteInTransactionAsync(
                token => GenerarAsync(request, token), IsolationLevel.ReadCommitted, cancellationToken);

        private async Task<AsientoPlanillaResponse> GenerarAsync(GenerarAsientoProvisionCommand request, CancellationToken ct)
        {
            var (periodo, tipoCodigo) = await ProvisionComun.PeriodoAsync(
                _uow, request.Year, request.Month, request.TipoTrabajadorCode, ct);
            await _uow.AcquireAppLockAsync($"provision:{periodo.Year}{periodo.Code}{tipoCodigo}", 15000, ct);

            var provision = await ProvisionComun.BuscarAsync(_uow, periodo.Year, periodo.Code, tipoCodigo, ct)
                ?? throw new InvalidOperationException("Calcule la provisión antes de generar su asiento contable.");
            if (!string.IsNullOrWhiteSpace(provision.AsientoContable))
                throw new InvalidOperationException($"La provisión ya tiene el asiento {provision.AsientoContable.Trim()}.");

            // Primera pasada para conocer el período y el tipo de asiento (y validar); la segunda lleva el número.
            var previa = await AsientoProvisionBuilder.BuildAsync(
                _uow, request.Year, request.Month, request.TipoTrabajadorCode, "00000", ct);
            Exigir(previa);

            var (anio, mes, tipo) = (previa.Asiento!.Anio, previa.Asiento.Mes, previa.Asiento.TipoAsientoCode);
            await _uow.AcquireAppLockAsync(AsientoNumeroGenerator.LockResource(anio, mes, tipo), 15000, ct);
            var numero = await AsientoNumeroGenerator.NextAsync(_uow, anio, mes, tipo, ct);

            var armado = await AsientoProvisionBuilder.BuildAsync(
                _uow, request.Year, request.Month, request.TipoTrabajadorCode, numero, ct);
            Exigir(armado);
            var asiento = armado.Asiento!;
            AsientoCuadre.EnsureBalanced(asiento);

            await _uow.Contabilidad.Transacciones.AsientosContables.AddAsync(asiento, ct);
            provision.AsientoContable = asiento.Codigo;
            await _uow.SaveChangesAsync(ct);

            return AsientoPlanillaComun.Respuesta(
                asiento, asiento.Codigo, true, armado.Personas, armado.NombresCuenta, new List<string>());
        }

        private static void Exigir(AsientoPlanillaArmado armado)
        {
            if (armado.Errores.Count > 0)
                throw new InvalidOperationException(string.Join(" ", armado.Errores.Take(5)));
        }
    }

    public class AnularAsientoProvisionCommandHandler : IRequestHandler<AnularAsientoProvisionCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public AnularAsientoProvisionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<Unit> Handle(AnularAsientoProvisionCommand request, CancellationToken cancellationToken)
            => _uow.ExecuteInTransactionAsync(
                async token =>
                {
                    var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpperInvariant();
                    var provision = await ProvisionComun.BuscarAsync(_uow, request.Year, request.Month.Trim(), tipo, token);
                    var codigo = provision?.AsientoContable?.Trim();
                    if (string.IsNullOrEmpty(codigo))
                        throw new InvalidOperationException("La provisión no tiene asiento contable.");

                    // La anulación también deja la provisión sin asiento.
                    await AsientoAnulacionService.AnularAsync(_uow, codigo, token);
                    await _uow.SaveChangesAsync(token);
                    return Unit.Value;
                },
                IsolationLevel.ReadCommitted,
                cancellationToken);
    }
}
