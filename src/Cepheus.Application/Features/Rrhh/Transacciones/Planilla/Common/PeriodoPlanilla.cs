using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Rrhh.Transacciones.Asistencia.Common;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.Planilla.Common
{
    /// <summary>
    /// Periodo que se procesa: una semana del calendario (obreros) o un mes (tipos de trabajador con tipo de
    /// planilla «M»). En el mensual el código es el número de mes: 01 a 12.
    /// </summary>
    internal sealed record PeriodoPlanilla(int Year, string Code, DateTime StartDate, DateTime EndDate, bool Mensual)
    {
        public const string TipoPlanillaMensual = "M";

        public int Mes => StartDate.Month;

        public static async Task<bool> EsMensualAsync(IUnitOfWork uow, string tipoTrabajadorCode, CancellationToken ct)
            => await uow.Rrhh.Catalogos.TiposTrabajador.Query().AsNoTracking()
                .AnyAsync(t => t.Code == tipoTrabajadorCode && t.TipoPlanillaCode == TipoPlanillaMensual, ct);

        public static PeriodoPlanilla DelMes(int year, int month)
        {
            var desde = new DateTime(year, month, 1);
            return new PeriodoPlanilla(year, month.ToString("00"), desde, desde.AddMonths(1).AddDays(-1), true);
        }

        public static async Task<PeriodoPlanilla> ResolverAsync(
            IUnitOfWork uow, int year, string code, string tipoTrabajadorCode, CancellationToken ct)
        {
            if (await EsMensualAsync(uow, tipoTrabajadorCode, ct))
            {
                if (!int.TryParse(code, out var month) || month < 1 || month > 12)
                    throw new KeyNotFoundException($"El mes {code} no es válido: use 01 a 12.");
                return DelMes(year, month);
            }

            var semana = await ContextoSemana.SemanaAsync(uow, year, code, ct);
            return new PeriodoPlanilla(year, semana.Code, semana.StartDate, semana.EndDate, false);
        }
    }
}
