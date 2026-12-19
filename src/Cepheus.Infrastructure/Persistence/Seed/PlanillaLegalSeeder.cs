using Cepheus.Domain.Administracion;
using Cepheus.Domain.Rrhh.Catalogos;
using Cepheus.Infrastructure.Persistence.ApplicationDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Parámetros legales de planilla de RRHH (bloque 1B): las definiciones de los Controles fijos del legacy
    /// (EsSalud, SNP, SCTR, SENATI, sueldo mínimo, topes...) y, para cada Programa que ya exista, sus permisos
    /// (VIEW, CREATE, UPDATE, EXPORT_EXCEL, EXPORT_PDF) asignados al rol Administrador.
    /// NO carga valores (tasas AFP, valores de controles, UIT, tramos): los del legacy son de 2004-2011 y los vigentes
    /// se ingresan desde las pantallas o desde la exportación de producción.
    /// Idempotente. Requiere que la migración ya esté aplicada.
    /// </summary>
    public static class PlanillaLegalSeeder
    {
        private const string AdministradorRoleName = "Administrador";

        private static readonly string[] Programas =
        {
            "CONTROLESFIJOS",
            "TASASAFP",
            "VALORESCONTROLFIJO",
            "RENTAQUINTAPARAM",
            "RENTAQUINTATRAMOS"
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
            await SeedControlesFijosAsync(context, cancellationToken);
            await SeedPermisosAsync(context, cancellationToken);
        }

        private static async Task SeedControlesFijosAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var existentes = await context.ControlesFijos.Select(x => x.Code).ToListAsync(ct);
            var datos = new[]
            {
                new ControlFijo { Code = "001", Name = "IPSS empleador", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "002", Name = "IPSS empleado", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "003", Name = "SNP empleador", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "004", Name = "SNP empleado", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "006", Name = "FONAVI empleado", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "007", Name = "S.C.T.R. salud alto riesgo", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "008", Name = "SENATI empleador", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "009", Name = "Monto tope", CalculationType = "M", IsActive = true },
                new ControlFijo { Code = "010", Name = "S.C.T.R. salud administrativo", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "011", Name = "Tope horario acumulado", CalculationType = "M", IsActive = true },
                new ControlFijo { Code = "012", Name = "Tiempo de espera inicial del marcador", CalculationType = "M", IsActive = true },
                new ControlFijo { Code = "013", Name = "Tiempo de espera después de grabar", CalculationType = "M", IsActive = true },
                new ControlFijo { Code = "014", Name = "S.C.T.R. salud socavón", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "015", Name = "Sueldo mínimo", CalculationType = "M", IsActive = true },
                new ControlFijo { Code = "016", Name = "S.C.T.R. pensión alto riesgo", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "017", Name = "S.C.T.R. pensión administrativo", CalculationType = "P", IsActive = true },
                new ControlFijo { Code = "018", Name = "S.C.T.R. pensión socavón", CalculationType = "P", IsActive = true }
            };

            foreach (var d in datos.Where(d => !existentes.Contains(d.Code)))
                context.ControlesFijos.Add(d);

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
