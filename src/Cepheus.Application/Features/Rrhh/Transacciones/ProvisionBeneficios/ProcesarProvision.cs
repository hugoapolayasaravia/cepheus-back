using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.ProvisionBeneficios
{
    public record ProcesarProvisionCommand(int Year, string Month, string TipoTrabajadorCode) : IRequest<ProcesarProvisionResult>;

    public record ProcesarProvisionResult(int Procesados, decimal Cts, decimal Vacaciones, decimal Gratificacion);

    internal static class ProvisionComun
    {
        public static async Task<(PeriodoPlanilla Periodo, string Tipo)> PeriodoAsync(
            IUnitOfWork uow, int year, string month, string tipoTrabajadorCode, CancellationToken ct)
        {
            var tipo = (tipoTrabajadorCode ?? string.Empty).Trim().ToUpperInvariant();
            if (!await PeriodoPlanilla.EsMensualAsync(uow, tipo, ct))
                throw new InvalidOperationException("La provisión de beneficios se calcula para tipos de trabajador con planilla mensual.");
            if (!int.TryParse(month, out var mes) || mes < 1 || mes > 12)
                throw new InvalidOperationException($"El mes {month} no es válido: use 01 a 12.");
            return (PeriodoPlanilla.DelMes(year, mes), tipo);
        }

        public static Task<ProvisionBeneficio?> BuscarAsync(
            IUnitOfWork uow, int year, string month, string tipo, CancellationToken ct)
            => uow.Rrhh.Transacciones.ProvisionesBeneficios.Query()
                .FirstOrDefaultAsync(p => p.Year == year && p.Month == month && p.TipoTrabajadorCode == tipo, ct);
    }

    /// <summary>Calcula (o recalcula) la provisión del mes para todo el personal con planilla procesada.</summary>
    public class ProcesarProvisionCommandHandler : IRequestHandler<ProcesarProvisionCommand, ProcesarProvisionResult>
    {
        private readonly IUnitOfWork _uow;

        public ProcesarProvisionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<ProcesarProvisionResult> Handle(ProcesarProvisionCommand request, CancellationToken cancellationToken)
            => _uow.ExecuteInTransactionAsync(
                token => ProcesarAsync(request, token), IsolationLevel.ReadCommitted, cancellationToken);

        private async Task<ProcesarProvisionResult> ProcesarAsync(ProcesarProvisionCommand request, CancellationToken ct)
        {
            var (periodo, tipo) = await ProvisionComun.PeriodoAsync(
                _uow, request.Year, request.Month, request.TipoTrabajadorCode, ct);
            var year = periodo.Year;
            var month = periodo.Code;
            await _uow.AcquireAppLockAsync($"provision:{year}{month}{tipo}", 15000, ct);

            var cabecera = await ProvisionComun.BuscarAsync(_uow, year, month, tipo, ct);
            if (!string.IsNullOrWhiteSpace(cabecera?.AsientoContable))
                throw new InvalidOperationException(
                    $"La provisión tiene el asiento contable {cabecera.AsientoContable.Trim()}. Anúlelo antes de recalcular.");

            var formulas = await ProvisionCalculo.FormulasAsync(_uow, tipo, ct);

            var planillas = await _uow.Rrhh.Transacciones.PlanillasTrabajador.Query().AsNoTracking()
                .Include(p => p.Lineas)
                .Where(p => p.Year == year && p.WeekCode == month && p.TipoTrabajadorCode == tipo)
                .OrderBy(p => p.TrabajadorCode)
                .ToListAsync(ct);
            if (planillas.Count == 0)
                throw new InvalidOperationException("Primero procese la planilla de ese mes y tipo de trabajador.");

            var codigos = planillas.Select(p => p.TrabajadorCode).ToList();
            var derechos = (await _uow.Rrhh.Maestros.TrabajadorBeneficios.Query().AsNoTracking()
                    .Where(b => codigos.Contains(b.TrabajadorCode))
                    .ToListAsync(ct))
                .GroupBy(b => b.TrabajadorCode.Trim())
                .ToDictionary(g => g.Key, g => g.First());

            if (cabecera is null)
            {
                cabecera = new ProvisionBeneficio { Year = year, Month = month, TipoTrabajadorCode = tipo };
                await _uow.Rrhh.Transacciones.ProvisionesBeneficios.AddAsync(cabecera, ct);
            }
            else
            {
                var id = cabecera.Id;
                foreach (var anterior in await _uow.Rrhh.Transacciones.ProvisionesBeneficiosDetalle.Query()
                             .Where(d => d.ProvisionBeneficioId == id).ToListAsync(ct))
                {
                    _uow.Rrhh.Transacciones.ProvisionesBeneficiosDetalle.Remove(anterior);
                }
                await _uow.SaveChangesAsync(ct);
            }

            decimal cts = 0, vacaciones = 0, gratificacion = 0;
            foreach (var planilla in planillas)
            {
                var variables = ProvisionCalculo.Variables(
                    planilla.SueldoBasico,
                    planilla.Lineas.GroupBy(l => l.ConceptoCode.Trim()).ToDictionary(g => g.Key, g => g.Sum(l => l.Amount)));
                derechos.TryGetValue(planilla.TrabajadorCode.Trim(), out var derecho);

                decimal Importe(Beneficio beneficio)
                {
                    // Sin registro de beneficios en la ficha le corresponden todos.
                    var leCorresponde = derecho is null || beneficio switch
                    {
                        Beneficio.Cts => derecho.Cts,
                        Beneficio.Vacaciones => derecho.Vacaciones,
                        _ => derecho.Gratificacion
                    };
                    var formula = formulas.FirstOrDefault(f => f.Beneficio == beneficio);
                    if (!leCorresponde || formula is null) return 0m;
                    return Math.Round(formula.Expresion.Evaluar(v => variables[v]), 2, MidpointRounding.AwayFromZero);
                }

                var detalle = new ProvisionBeneficioDetalle
                {
                    TrabajadorCode = planilla.TrabajadorCode,
                    SueldoBasico = planilla.SueldoBasico,
                    OtrosIngresos = variables["COM"] + variables["AFA"] + variables["BON"] + variables["HEX"],
                    Guardias = variables["GLM"],
                    Cts = Importe(Beneficio.Cts),
                    Vacaciones = Importe(Beneficio.Vacaciones),
                    Gratificacion = Importe(Beneficio.Gratificacion)
                };
                detalle.Total = detalle.Cts + detalle.Vacaciones + detalle.Gratificacion;
                cabecera.Detalles.Add(detalle);
                cts += detalle.Cts;
                vacaciones += detalle.Vacaciones;
                gratificacion += detalle.Gratificacion;
            }

            await _uow.SaveChangesAsync(ct);
            return new ProcesarProvisionResult(planillas.Count, cts, vacaciones, gratificacion);
        }
    }
}
