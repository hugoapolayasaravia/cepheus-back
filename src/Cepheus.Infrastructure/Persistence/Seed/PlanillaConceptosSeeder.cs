using Cepheus.Domain.Administracion;
using Cepheus.Infrastructure.Persistence.ApplicationDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Conceptos, variables y fórmulas de planilla de RRHH (bloque 1C): para cada Programa que ya exista crea sus
    /// permisos (VIEW, CREATE, UPDATE, EXPORT_EXCEL, EXPORT_PDF) y los asigna al rol Administrador.
    /// No carga datos: los conceptos, variables y fórmulas se cargan con el script SQL de prueba (copia del legacy)
    /// o desde la exportación de producción. Idempotente. Requiere que la migración ya esté aplicada.
    /// </summary>
    public static class PlanillaConceptosSeeder
    {
        private const string AdministradorRoleName = "Administrador";

        private static readonly string[] Programas =
        {
            "CONCEPTOS",
            "CONCEPTOSAFECTA",
            "CONCEPTOSTIPOTRAB",
            "VARIABLESPLANILLA",
            "FORMULASPLANILLA"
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
            await SeedPermisosAsync(context, cancellationToken);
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
