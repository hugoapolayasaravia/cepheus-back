using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.HorariosSemana.Common
{
    /// <summary>Reglas compartidas: subárea del trabajador y horarios que su subárea permite.</summary>
    internal static class HorariosSemanaRules
    {
        /// <summary>Subárea vigente de cada trabajador (la del último dato laboral activo).</summary>
        public static async Task<Dictionary<string, string?>> SubAreasAsync(
            IUnitOfWork uow, IReadOnlyCollection<string> trabajadores, CancellationToken ct)
        {
            var filas = await uow.Rrhh.Maestros.TrabajadorLaborals.Query()
                .AsNoTracking()
                .Where(l => l.IsActive && trabajadores.Contains(l.TrabajadorCode))
                .OrderBy(l => l.Id)
                .Select(l => new { l.TrabajadorCode, l.SubAreaCode })
                .ToListAsync(ct);

            var map = new Dictionary<string, string?>();
            foreach (var f in filas) map[f.TrabajadorCode] = f.SubAreaCode;
            return map;
        }

        /// <summary>Horarios permitidos por subárea. Una subárea sin horarios configurados no tiene restricción.</summary>
        public static async Task<Dictionary<string, HashSet<string>>> PermitidosAsync(
            IUnitOfWork uow, IReadOnlyCollection<string> subAreas, CancellationToken ct)
        {
            var filas = await uow.Rrhh.Catalogos.HorariosSubAreas.Query()
                .AsNoTracking()
                .Where(h => h.IsActive && subAreas.Contains(h.SubAreaCode))
                .Select(h => new { h.SubAreaCode, h.HorarioCode })
                .ToListAsync(ct);

            var map = new Dictionary<string, HashSet<string>>();
            foreach (var f in filas)
            {
                if (!map.TryGetValue(f.SubAreaCode, out var set)) map[f.SubAreaCode] = set = new HashSet<string>();
                set.Add(f.HorarioCode);
            }
            return map;
        }

        public static bool EstaPermitido(
            string? subArea, string horario, IReadOnlyDictionary<string, HashSet<string>> permitidos)
            => subArea is null
               || !permitidos.TryGetValue(subArea, out var set)
               || set.Count == 0
               || set.Contains(horario);
    }
}
