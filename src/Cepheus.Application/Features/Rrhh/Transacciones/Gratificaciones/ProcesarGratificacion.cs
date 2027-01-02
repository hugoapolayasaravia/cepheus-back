using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Gratificaciones
{
    public record ProcesarGratificacionCommand(
        int Year, string Month, string TipoTrabajadorCode, DateTime? LaborDesde = null, DateTime? LaborHasta = null)
        : IRequest<ProcesarGratificacionResult>;

    public record ProcesarGratificacionResult(int Procesados, decimal Total);

    /// <summary>Calcula (o recalcula) la gratificación de julio o diciembre.</summary>
    public class ProcesarGratificacionCommandHandler
        : IRequestHandler<ProcesarGratificacionCommand, ProcesarGratificacionResult>
    {
        private readonly IUnitOfWork _uow;

        public ProcesarGratificacionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<ProcesarGratificacionResult> Handle(
            ProcesarGratificacionCommand request, CancellationToken cancellationToken)
            => _uow.ExecuteInTransactionAsync(
                token => ProcesarAsync(request, token), IsolationLevel.ReadCommitted, cancellationToken);

        private async Task<ProcesarGratificacionResult> ProcesarAsync(
            ProcesarGratificacionCommand request, CancellationToken ct)
        {
            var year = request.Year;
            var month = (request.Month ?? string.Empty).Trim();
            var tipo = (request.TipoTrabajadorCode ?? string.Empty).Trim().ToUpperInvariant();

            if (month != "07" && month != "12")
                throw new InvalidOperationException("La gratificación se paga en julio (07) o en diciembre (12).");
            if (!await PeriodoPlanilla.EsMensualAsync(_uow, tipo, ct))
                throw new InvalidOperationException("Por ahora la gratificación se calcula para tipos de trabajador con planilla mensual.");
            await _uow.AcquireAppLockAsync($"gratificacion:{year}{month}{tipo}", 15000, ct);

            if (await _uow.Rrhh.Transacciones.PlanillaCierres.Query()
                    .AnyAsync(c => c.Year == year && c.WeekCode == month && c.TipoTrabajadorCode == tipo, ct))
                throw new InvalidOperationException("El mes de pago está cerrado. Reábralo en la planilla para recalcular.");

            // Semestre enero-junio o julio-diciembre. Para diciembre se promedia de junio a noviembre,
            // porque la planilla de diciembre todavía no existe.
            var julio = month == "07";
            // Los meses laborados se cuentan en el semestre, salvo que se indiquen otras fechas.
            var desde = request.LaborDesde?.Date ?? new DateTime(year, julio ? 1 : 7, 1);
            var hasta = request.LaborHasta?.Date ?? new DateTime(year, julio ? 6 : 12, julio ? 30 : 31);
            if (desde.Year != year || hasta.Year != year || hasta < desde
                || (hasta.Month - desde.Month) > 5)
                throw new InvalidOperationException($"El periodo laborado debe estar dentro de {year} y no pasar de seis meses.");
            var primerMes = julio ? 1 : 6;
            var mesesPromedio = Enumerable.Range(primerMes, 6).Select(m => m.ToString("00")).ToList();

            var formulas = await _uow.Rrhh.Catalogos.FormulasPlanilla.Query().AsNoTracking()
                .Where(f => f.FormulaType == GratificacionCalculo.TipoFormulaGratificacion
                            && f.TipoTrabajadorCode == tipo && f.IsActive)
                .ToListAsync(ct);
            if (formulas.Count != 1)
                throw new InvalidOperationException(
                    $"Debe haber una sola fórmula de pago de gratificación (tipo {GratificacionCalculo.TipoFormulaGratificacion}) para el tipo de trabajador {tipo}; hay {formulas.Count}.");

            ExpresionPlanilla formula;
            try { formula = ExpresionPlanilla.Compilar(formulas[0].Expression); }
            catch (FormatException ex)
            {
                throw new InvalidOperationException($"La fórmula {formulas[0].Code} no es válida: {ex.Message}");
            }

            var variables = (await _uow.Rrhh.Catalogos.VariablesPlanilla.Query().AsNoTracking()
                    .Where(v => v.IsActive)
                    .Select(v => new { v.Code, v.Kind, v.Definition })
                    .ToListAsync(ct))
                .ToDictionary(v => v.Code.Trim(),
                    v => new VariableGratificacion(v.Code.Trim(), v.Kind.Trim(), v.Definition),
                    StringComparer.OrdinalIgnoreCase);

            // Personal vigente del tipo, con su último dato laboral activo.
            var activos = _uow.Rrhh.Maestros.TrabajadorLaborals.Query().AsNoTracking().Where(l => l.IsActive);
            var laborales = (await activos
                    .Where(l => l.TipoTrabajadorCode == tipo
                                && (l.FechaCese == null || l.FechaCese >= hasta)
                                && !activos.Any(o => o.TrabajadorCode == l.TrabajadorCode && o.Id > l.Id))
                    .Select(l => new { l.TrabajadorCode, l.FechaIngreso })
                    .ToListAsync(ct))
                .ToDictionary(l => l.TrabajadorCode, l => l.FechaIngreso);
            var codigos = laborales.Keys.ToList();

            var planillas = (await _uow.Rrhh.Transacciones.PlanillasTrabajador.Query().AsNoTracking()
                    .Include(p => p.Lineas)
                    .Where(p => p.Year == year && mesesPromedio.Contains(p.WeekCode) && p.TipoTrabajadorCode == tipo
                                && codigos.Contains(p.TrabajadorCode))
                    .ToListAsync(ct))
                .GroupBy(p => p.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g.OrderBy(p => p.WeekCode).ToList());
            if (planillas.Count == 0)
                throw new InvalidOperationException(
                    $"No hay planillas procesadas entre los meses {mesesPromedio[0]} y {mesesPromedio[^1]} de {year} para ese tipo de trabajador.");

            var sinDerecho = (await _uow.Rrhh.Maestros.TrabajadorBeneficios.Query().AsNoTracking()
                    .Where(b => codigos.Contains(b.TrabajadorCode) && !b.Gratificacion)
                    .Select(b => b.TrabajadorCode)
                    .ToListAsync(ct))
                .Select(c => c.Trim())
                .ToHashSet();
            var hijos = (await _uow.Rrhh.Maestros.TrabajadorRemuneracions.Query().AsNoTracking()
                    .Where(x => x.IsActive && codigos.Contains(x.TrabajadorCode))
                    .Select(x => new { x.TrabajadorCode, x.HijosAsignacionFamiliar })
                    .ToListAsync(ct))
                .GroupBy(x => x.TrabajadorCode)
                .ToDictionary(g => g.Key, g => g.First().HijosAsignacionFamiliar);

            var cabecera = await _uow.Rrhh.Transacciones.Gratificaciones.Query()
                .FirstOrDefaultAsync(g => g.Year == year && g.Month == month && g.TipoTrabajadorCode == tipo, ct);
            if (cabecera is null)
            {
                cabecera = new Gratificacion { Year = year, Month = month, TipoTrabajadorCode = tipo };
                await _uow.Rrhh.Transacciones.Gratificaciones.AddAsync(cabecera, ct);
            }
            else
            {
                var id = cabecera.Id;
                foreach (var anterior in await _uow.Rrhh.Transacciones.GratificacionesDetalle.Query()
                             .Where(d => d.GratificacionId == id).ToListAsync(ct))
                {
                    _uow.Rrhh.Transacciones.GratificacionesDetalle.Remove(anterior);
                }
                await _uow.SaveChangesAsync(ct);
            }
            cabecera.LaborDesde = desde;
            cabecera.LaborHasta = hasta;

            var procesados = 0;
            var total = 0m;
            foreach (var (codigo, suyas) in planillas.OrderBy(p => p.Key))
            {
                if (sinDerecho.Contains(codigo.Trim())) continue;
                if (GratificacionCalculo.TiempoLaborado(laborales[codigo], desde, hasta) is not { } tiempo) continue;

                var sueldo = suyas[^1].SueldoBasico;
                var conAsignacion = hijos.GetValueOrDefault(codigo) >= 1;
                var meses = suyas
                    .Select(p => (IReadOnlyDictionary<string, decimal>)p.Lineas
                        .GroupBy(l => l.ConceptoCode.Trim())
                        .ToDictionary(g => g.Key, g => g.Sum(l => l.Amount)))
                    .ToList();
                var valor = GratificacionCalculo.Valores(variables, sueldo, conAsignacion, meses);

                var computable = Math.Round(formula.Evaluar(valor), 2, MidpointRounding.AwayFromZero);
                var importe = GratificacionCalculo.Importe(computable, tiempo.Meses, tiempo.Dias);
                if (importe <= 0) continue;

                var asignacion = conAsignacion && formula.Variables.Contains("ASF")
                    ? Math.Round(valor("ASF"), 2, MidpointRounding.AwayFromZero)
                    : 0m;

                cabecera.Detalles.Add(new GratificacionDetalle
                {
                    TrabajadorCode = codigo,
                    SueldoBasico = sueldo,
                    AsignacionFamiliar = asignacion,
                    Promedios = computable - Math.Round(sueldo, 2, MidpointRounding.AwayFromZero) - asignacion,
                    Base = computable,
                    Meses = tiempo.Meses,
                    Dias = tiempo.Dias,
                    Importe = importe
                });
                procesados++;
                total += importe;
            }

            await _uow.SaveChangesAsync(ct);
            return new ProcesarGratificacionResult(procesados, total);
        }
    }
}
