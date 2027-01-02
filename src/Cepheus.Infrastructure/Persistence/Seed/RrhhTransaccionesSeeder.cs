using Cepheus.Domain.Administracion;
using Cepheus.Infrastructure.Persistence.ApplicationDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Transacciones de RRHH (fase 2C): crea el programa Tareo semanal y, para cada Programa que ya exista, sus
    /// permisos y los asigna al rol Administrador. No carga datos. Idempotente. Requiere la migración aplicada.
    /// </summary>
    public static class RrhhTransaccionesSeeder
    {
        private const string AdministradorRoleName = "Administrador";

        private static readonly string[] Programas =
        {
            "HORARIOSSEMANA",
            "TAREOSEMANAL",
            "PLANILLASEMANAL",
            "NOVEDADESSEMANA",
            "PRESTAMOSPERSONAL",
            "PROVISIONBENEFICIOS",
            "GRATIFICACIONES",
            "CONCEPTOSCALCULO"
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
            await SeedProgramaTareoAsync(context, cancellationToken);
            await SeedProgramaPlanillaAsync(context, cancellationToken);
            await SeedProgramaNovedadesAsync(context, cancellationToken);
            await SeedProgramaPrestamosAsync(context, cancellationToken);
            await SeedProgramaConceptosCalculoAsync(context, cancellationToken);
            await SeedProgramaProvisionAsync(context, cancellationToken);
            await SeedProgramaGratificacionAsync(context, cancellationToken);
            await SeedPermisosAsync(context, cancellationToken);
        }

        /// <summary>Crea el programa "Tareo semanal" en el mismo submódulo que la asignación de horarios.</summary>
        private static async Task SeedProgramaTareoAsync(ApplicationDbContext context, CancellationToken ct)
        {
            if (await context.Programas.AnyAsync(p => p.Code == "TAREOSEMANAL", ct)) return;

            var horarios = await context.Programas.FirstOrDefaultAsync(p => p.Code == "HORARIOSSEMANA", ct);
            if (horarios is null) return;

            context.Programas.Add(new Programa
            {
                SubmoduloId = horarios.SubmoduloId,
                Code = "TAREOSEMANAL",
                Name = "Tareo semanal",
                Route = "/rrhh/transacciones/tareo",
                DisplayOrder = horarios.DisplayOrder + 1,
                IsActive = true
            });
            await context.SaveChangesAsync(ct);
        }

        /// <summary>Crea el programa "Planilla semanal" junto al tareo.</summary>
        private static async Task SeedProgramaPlanillaAsync(ApplicationDbContext context, CancellationToken ct)
        {
            if (await context.Programas.AnyAsync(p => p.Code == "PLANILLASEMANAL", ct)) return;

            var tareo = await context.Programas.FirstOrDefaultAsync(p => p.Code == "TAREOSEMANAL", ct);
            if (tareo is null) return;

            context.Programas.Add(new Programa
            {
                SubmoduloId = tareo.SubmoduloId,
                Code = "PLANILLASEMANAL",
                Name = "Planilla semanal",
                Route = "/rrhh/transacciones/planilla",
                DisplayOrder = tareo.DisplayOrder + 1,
                IsActive = true
            });
            await context.SaveChangesAsync(ct);
        }

        /// <summary>Crea el programa "Novedades de la semana" antes de la planilla.</summary>
        private static async Task SeedProgramaNovedadesAsync(ApplicationDbContext context, CancellationToken ct)
        {
            if (await context.Programas.AnyAsync(p => p.Code == "NOVEDADESSEMANA", ct)) return;

            var tareo = await context.Programas.FirstOrDefaultAsync(p => p.Code == "TAREOSEMANAL", ct);
            if (tareo is null) return;

            context.Programas.Add(new Programa
            {
                SubmoduloId = tareo.SubmoduloId,
                Code = "NOVEDADESSEMANA",
                Name = "Novedades de la semana",
                Route = "/rrhh/transacciones/novedades",
                DisplayOrder = tareo.DisplayOrder + 1,
                IsActive = true
            });
            await context.SaveChangesAsync(ct);
        }

        /// <summary>Crea el programa "Préstamos al personal" junto a las novedades.</summary>
        private static async Task SeedProgramaPrestamosAsync(ApplicationDbContext context, CancellationToken ct)
        {
            if (await context.Programas.AnyAsync(p => p.Code == "PRESTAMOSPERSONAL", ct)) return;

            var tareo = await context.Programas.FirstOrDefaultAsync(p => p.Code == "TAREOSEMANAL", ct);
            if (tareo is null) return;

            context.Programas.Add(new Programa
            {
                SubmoduloId = tareo.SubmoduloId,
                Code = "PRESTAMOSPERSONAL",
                Name = "Préstamos al personal",
                Route = "/rrhh/transacciones/prestamos",
                DisplayOrder = tareo.DisplayOrder + 1,
                IsActive = true
            });
            await context.SaveChangesAsync(ct);
        }

        /// <summary>Crea "Conceptos a calcular" en Parámetros de planilla, junto a las fórmulas.</summary>
        private static async Task SeedProgramaConceptosCalculoAsync(ApplicationDbContext context, CancellationToken ct)
        {
            if (await context.Programas.AnyAsync(p => p.Code == "CONCEPTOSCALCULO", ct)) return;

            var formulas = await context.Programas.FirstOrDefaultAsync(p => p.Code == "FORMULASPLANILLA", ct)
                           ?? await context.Programas.FirstOrDefaultAsync(p => p.Code == "TAREOSEMANAL", ct);
            if (formulas is null) return;

            context.Programas.Add(new Programa
            {
                SubmoduloId = formulas.SubmoduloId,
                Code = "CONCEPTOSCALCULO",
                Name = "Conceptos a calcular",
                Route = "/rrhh/planilla/conceptos-calculo",
                DisplayOrder = formulas.DisplayOrder + 1,
                IsActive = true
            });
            await context.SaveChangesAsync(ct);
        }

        /// <summary>Crea "Provisión de beneficios sociales" después de la planilla.</summary>
        private static async Task SeedProgramaProvisionAsync(ApplicationDbContext context, CancellationToken ct)
        {
            if (await context.Programas.AnyAsync(p => p.Code == "PROVISIONBENEFICIOS", ct)) return;

            var planilla = await context.Programas.FirstOrDefaultAsync(p => p.Code == "PLANILLASEMANAL", ct);
            if (planilla is null) return;

            context.Programas.Add(new Programa
            {
                SubmoduloId = planilla.SubmoduloId,
                Code = "PROVISIONBENEFICIOS",
                Name = "Provisión de beneficios sociales",
                Route = "/rrhh/transacciones/provision-beneficios",
                DisplayOrder = planilla.DisplayOrder + 1,
                IsActive = true
            });
            await context.SaveChangesAsync(ct);
        }

        /// <summary>Crea "Gratificaciones" después de la provisión.</summary>
        private static async Task SeedProgramaGratificacionAsync(ApplicationDbContext context, CancellationToken ct)
        {
            if (await context.Programas.AnyAsync(p => p.Code == "GRATIFICACIONES", ct)) return;

            var provision = await context.Programas.FirstOrDefaultAsync(p => p.Code == "PROVISIONBENEFICIOS", ct);
            if (provision is null) return;

            context.Programas.Add(new Programa
            {
                SubmoduloId = provision.SubmoduloId,
                Code = "GRATIFICACIONES",
                Name = "Gratificaciones",
                Route = "/rrhh/transacciones/gratificaciones",
                DisplayOrder = provision.DisplayOrder + 1,
                IsActive = true
            });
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
