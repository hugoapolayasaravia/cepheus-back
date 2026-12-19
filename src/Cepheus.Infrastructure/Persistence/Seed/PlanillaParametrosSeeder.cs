using Cepheus.Domain.Administracion;
using Cepheus.Domain.Rrhh.Catalogos;
using Cepheus.Infrastructure.Persistence.ApplicationDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Parámetros de planilla de RRHH (bloque 1A): datos del legacy de los catálogos Tipos de planilla, Tipos de concepto,
    /// Motivos de día y Topes de horas ordinarias; y, para cada Programa que ya exista, sus permisos asignados al rol
    /// Administrador (VIEW, CREATE, UPDATE, EXPORT_EXCEL, EXPORT_PDF).
    /// Idempotente: solo agrega lo que falta y nunca pisa valores ya modificados. Los Programas se crean desde la
    /// administración (Submódulo "Parámetros de planilla" del módulo de RRHH); si aún no existen se omiten.
    /// Requiere que la migración ya esté aplicada.
    /// </summary>
    public static class PlanillaParametrosSeeder
    {
        private const string AdministradorRoleName = "Administrador";

        private static readonly string[] Programas =
        {
            "TIPOSPLANILLA",
            "TIPOSCONCEPTO",
            "MOTIVOSDIA",
            "TOPESHORASORD"
        };

        private static readonly (string Code, string Name)[] Permisos =
        {
            ("VIEW", "Consultar"),
            ("CREATE", "Crear"),
            ("UPDATE", "Modificar"),
            ("EXPORT_EXCEL", "Exportar a Excel"),
            ("EXPORT_PDF", "Exportar a PDF"),
        };

        public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
        {
            await SeedTiposPlanillaAsync(context, cancellationToken);
            await SeedTiposConceptoAsync(context, cancellationToken);
            await SeedMotivosDiaAsync(context, cancellationToken);
            await SeedTopesHorasOrdinariasAsync(context, cancellationToken);
            await SeedPermisosAsync(context, cancellationToken);
        }

        private static async Task SeedTiposPlanillaAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var existentes = await context.TiposPlanilla.Select(x => x.Code).ToListAsync(ct);
            var datos = new[]
            {
                new TipoPlanilla { Code = "M", Name = "Mensual", HoursPerPeriod = 240m, DaysPerPeriod = 30, IsActive = true },
                new TipoPlanilla { Code = "Q", Name = "Quincenal", HoursPerPeriod = 0m, DaysPerPeriod = 0, IsActive = true },
                new TipoPlanilla { Code = "S", Name = "Semanal", HoursPerPeriod = 0m, DaysPerPeriod = 0, IsActive = true },
            };

            foreach (var d in datos.Where(d => !existentes.Contains(d.Code)))
                context.TiposPlanilla.Add(d);

            await context.SaveChangesAsync(ct);
        }

        private static async Task SeedTiposConceptoAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var existentes = await context.TiposConcepto.Select(x => x.Code).ToListAsync(ct);
            var datos = new[]
            {
                new TipoConcepto { Code = "0100", Name = "Ingresos", IsActive = true },
                new TipoConcepto { Code = "0200", Name = "Ingresos: asignaciones", IsActive = true },
                new TipoConcepto { Code = "0300", Name = "Ingresos: bonificaciones", IsActive = true },
                new TipoConcepto { Code = "0400", Name = "Ingresos: gratificaciones / aguinaldos", IsActive = true },
                new TipoConcepto { Code = "0500", Name = "Ingresos: indemnizaciones", IsActive = true },
                new TipoConcepto { Code = "0600", Name = "Aportaciones del trabajador / pensionista", IsActive = true },
                new TipoConcepto { Code = "0700", Name = "Descuentos al trabajador", IsActive = true },
                new TipoConcepto { Code = "0800", Name = "Aportaciones de cargo del empleador", IsActive = true },
                new TipoConcepto { Code = "0900", Name = "Conceptos varios", IsActive = true },
                new TipoConcepto { Code = "1000", Name = "Otros conceptos", IsActive = true },
                new TipoConcepto { Code = "2000", Name = "Régimen laboral público", IsActive = true },
            };

            foreach (var d in datos.Where(d => !existentes.Contains(d.Code)))
                context.TiposConcepto.Add(d);

            await context.SaveChangesAsync(ct);
        }

        private static async Task SeedMotivosDiaAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var existentes = await context.MotivosDia.Select(x => x.Code).ToListAsync(ct);
            var datos = new[]
            {
                new MotivoDia { Code = "01", Name = "Normal", Abbreviation = "NR", IsActive = true },
                new MotivoDia { Code = "02", Name = "Subsidio", Abbreviation = "SB", IsActive = true },
                new MotivoDia { Code = "03", Name = "Falta", Abbreviation = "FA", IsActive = true },
                new MotivoDia { Code = "04", Name = "Permiso sin goce", Abbreviation = "PS", IsActive = true },
                new MotivoDia { Code = "05", Name = "Permiso con goce", Abbreviation = "PC", IsActive = true },
                new MotivoDia { Code = "06", Name = "Permiso EsSalud", Abbreviation = "PE", IsActive = true },
                new MotivoDia { Code = "07", Name = "Permiso sindical", Abbreviation = "SI", IsActive = true },
                new MotivoDia { Code = "08", Name = "Vacaciones", Abbreviation = "VA", IsActive = true },
                new MotivoDia { Code = "09", Name = "Descanso médico", Abbreviation = "DS", IsActive = true },
                new MotivoDia { Code = "10", Name = "Suspensión", Abbreviation = "SU", IsActive = true },
            };

            foreach (var d in datos.Where(d => !existentes.Contains(d.Code)))
                context.MotivosDia.Add(d);

            await context.SaveChangesAsync(ct);
        }

        private static async Task SeedTopesHorasOrdinariasAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var existentes = await context.TopesHorasOrdinarias.Select(x => x.Code).ToListAsync(ct);
            var datos = new[]
            {
                new TopeHorasOrdinarias { Code = "01", Name = "Estándar", Hours = 48m, IsActive = true },
                new TopeHorasOrdinarias { Code = "02", Name = "Sin fiscalización", Hours = 45m, IsActive = true },
                new TopeHorasOrdinarias { Code = "03", Name = "Trabajo en campo", Hours = 0m, IsActive = true },
            };

            foreach (var d in datos.Where(d => !existentes.Contains(d.Code)))
                context.TopesHorasOrdinarias.Add(d);

            await context.SaveChangesAsync(ct);
        }

        private static async Task SeedPermisosAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == AdministradorRoleName, ct);

            foreach (var programaCode in Programas)
            {
                var programa = await context.Programas.FirstOrDefaultAsync(p => p.Code == programaCode, ct);
                if (programa is null) continue;

                var ids = new List<int>();
                foreach (var (code, name) in Permisos)
                {
                    var permission = await context.Permissions
                        .FirstOrDefaultAsync(p => p.ProgramaId == programa.Id && p.Code == code, ct);

                    if (permission is null)
                    {
                        permission = new Permission { ProgramaId = programa.Id, Code = code, Name = name, IsActive = true };
                        context.Permissions.Add(permission);
                        await context.SaveChangesAsync(ct);
                    }

                    ids.Add(permission.Id);
                }

                if (adminRole is null) continue;

                var asignados = await context.PermissionRoles
                    .Where(pr => pr.RoleId == adminRole.Id)
                    .Select(pr => pr.PermissionId)
                    .ToListAsync(ct);

                foreach (var id in ids.Except(asignados))
                    context.PermissionRoles.Add(new PermissionRole { RoleId = adminRole.Id, PermissionId = id });

                await context.SaveChangesAsync(ct);
            }
        }
    }
}
