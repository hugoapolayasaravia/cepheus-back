using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Calculo;
using Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.ProcesarPlanilla
{
    /// <summary>UIT, tramos y acumulados del año para calcular la quinta categoría del mes.</summary>
    internal sealed class DatosQuinta
    {
        private readonly int _mes;
        private readonly decimal _uit;
        private readonly IReadOnlyList<TramoQuinta> _tramos;
        private readonly Dictionary<string, AcumuladoQuinta> _acumulados;

        private DatosQuinta(int mes, decimal uit, IReadOnlyList<TramoQuinta> tramos,
            Dictionary<string, AcumuladoQuinta> acumulados)
        {
            _mes = mes;
            _uit = uit;
            _tramos = tramos;
            _acumulados = acumulados;
        }

        public static async Task<DatosQuinta> CargarAsync(
            IUnitOfWork uow, PeriodoPlanilla periodo, IReadOnlyCollection<string> trabajadores, CancellationToken ct)
        {
            var year = periodo.Year;
            var code = periodo.Code;

            var uit = await uow.Rrhh.Catalogos.RentaQuintaParametros.Query().AsNoTracking()
                .Where(p => p.IsActive && p.Year == year && p.TipoPlanillaCode == PeriodoPlanilla.TipoPlanillaMensual)
                .Select(p => (decimal?)p.UitAmount)
                .FirstOrDefaultAsync(ct)
                ?? throw new InvalidOperationException(
                    $"Falta el parámetro de renta de quinta categoría (UIT) del año {year} para la planilla mensual.");

            var tramos = (await uow.Rrhh.Catalogos.RentaQuintaTramos.Query().AsNoTracking()
                    .Where(t => t.IsActive && t.Year == year)
                    .OrderBy(t => t.Sequence)
                    .ToListAsync(ct))
                .Select(t => new TramoQuinta(t.FromUit, t.ToUit, t.Rate))
                .ToList();
            if (tramos.Count == 0)
                throw new InvalidOperationException($"Faltan los tramos de renta de quinta categoría del año {year}.");

            // Meses anteriores del mismo año. Solo planillas mensuales: en las semanales el código es la semana.
            var mensuales = await uow.Rrhh.Catalogos.TiposTrabajador.Query().AsNoTracking()
                .Where(t => t.TipoPlanillaCode == PeriodoPlanilla.TipoPlanillaMensual)
                .Select(t => t.Code)
                .ToListAsync(ct);

            var anteriores = await uow.Rrhh.Transacciones.PlanillasTrabajador.Query().AsNoTracking()
                .Where(p => p.Year == year && string.Compare(p.WeekCode, code) < 0
                            && mensuales.Contains(p.TipoTrabajadorCode) && trabajadores.Contains(p.TrabajadorCode))
                .Select(p => new
                {
                    p.TrabajadorCode,
                    p.WeekCode,
                    p.AfectoQuinta,
                    Retenido = p.Lineas.Where(l => l.ConceptoCode == ProcesarPlanillaCommandHandler.ConceptoQuinta)
                        .Sum(l => l.Amount)
                })
                .ToListAsync(ct);

            var corte = QuintaCalculator.MesCorte(periodo.Mes).ToString("00");
            var acumulados = anteriores
                .GroupBy(p => p.TrabajadorCode)
                .ToDictionary(g => g.Key, g => new AcumuladoQuinta(
                    g.Sum(p => p.AfectoQuinta),
                    g.Where(p => string.CompareOrdinal(p.WeekCode, corte) <= 0).Sum(p => p.Retenido)));

            return new DatosQuinta(periodo.Mes, uit, tramos, acumulados);
        }

        /// <param name="afectos">Importe de cada concepto de ingreso afecto a quinta, por código de 4 dígitos.</param>
        public decimal Retencion(
            string trabajador, IReadOnlyDictionary<string, decimal> afectos, IReadOnlySet<string> fijos)
            => QuintaCalculator.Retencion(
                _mes,
                afectos.Where(a => fijos.Contains(a.Key)).Sum(a => a.Value),
                afectos.Where(a => !fijos.Contains(a.Key)).Sum(a => a.Value),
                _acumulados.GetValueOrDefault(trabajador) ?? new AcumuladoQuinta(0, 0),
                _uit, _tramos);
    }
}
