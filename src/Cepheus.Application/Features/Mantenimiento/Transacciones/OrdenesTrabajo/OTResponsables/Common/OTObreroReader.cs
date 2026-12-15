using Cepheus.Application.Comun.Interfaces.UnitOfWork;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.Common
{
    /// <summary>Trabajador de tipo OBRERO con su sueldo básico vigente (RRHH).</summary>
    public sealed class OTObreroResponse
    {
        public string Code { get; set; } = default!;
        public string Nombre { get; set; } = default!;
        public decimal Basico { get; set; }
        public string? MonedaCode { get; set; }
    }

    /// <summary>
    /// Origen único del personal de una Orden de Trabajo. Solo se asignan trabajadores de tipo OBRERO
    /// (rrhh.TrabajadorLaboral.TipoTrabajador cuyo nombre es OBRERO, igual que el legacy: TTrabajadores.Tipo = 'O')
    /// que no hayan cesado, y el básico por hora = rrhh.TrabajadorRemuneracion.SueldoBasico (registro activo, mensual) ÷ 240.
    /// </summary>
    internal static class OTObreroReader
    {
        /// <summary>Horas del mes para llevar el sueldo básico mensual a valor por hora (30 días × 8 horas).</summary>
        public const decimal HorasMes = 240m;

        public static IQueryable<OTObreroResponse> Query(IUnitOfWork uow)
        {
            var hoy = DateTime.Today;
            var laborales = uow.Rrhh.Maestros.TrabajadorLaborals.Query()
                .Where(l => l.IsActive
                    && l.TipoTrabajador != null
                    && l.TipoTrabajador.Name.ToUpper().Contains("OBRERO")
                    && (l.FechaCese == null || l.FechaCese > hoy));
            var remuneraciones = uow.Rrhh.Maestros.TrabajadorRemuneracions.Query().Where(r => r.IsActive);

            return from l in laborales
                   join t in uow.Rrhh.Maestros.Trabajadores.Query() on l.TrabajadorCode equals t.Code
                   join r in remuneraciones on t.Code equals r.TrabajadorCode into rs
                   from r in rs.DefaultIfEmpty()
                   select new OTObreroResponse
                   {
                       Code = t.Code,
                       Nombre = ((t.PaternalSurname ?? "") + " " + (t.MaternalSurname ?? "") + " " + (t.FirstNames ?? "")).Trim(),
                       Basico = r == null ? 0m : Math.Round(r.SueldoBasico / HorasMes, 2),
                       MonedaCode = r == null ? null : r.MonedaCode
                   };
        }

        /// <summary>Devuelve el obrero o lanza el mensaje a mostrar si no existe / no es obrero.</summary>
        public static async Task<OTObreroResponse> ObtenerAsync(IUnitOfWork uow, string trabajadorCode, CancellationToken ct)
        {
            var code = trabajadorCode.Trim().ToUpperInvariant();
            var obrero = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                .FirstOrDefaultAsync(Query(uow).Where(o => o.Code == code), ct);
            return obrero ?? throw new InvalidOperationException(
                $"El trabajador {code} no existe o no es de tipo OBRERO. Solo se puede asignar personal obrero a la orden de trabajo.");
        }

        public static decimal Costo(decimal tiempo, decimal basico) => Math.Round(tiempo * basico, 2, MidpointRounding.AwayFromZero);
    }
}
