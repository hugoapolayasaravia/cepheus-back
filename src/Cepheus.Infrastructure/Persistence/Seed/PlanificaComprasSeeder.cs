using Cepheus.Domain.Administracion;
using Cepheus.Domain.Logistica.Transacciones;
using Cepheus.Infrastructure.Persistence.ApplicationDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Datos iniciales de la Planificación de Compras (valores por defecto que usaban los SP pln_sp_* cuando faltaba un dato):
    /// parámetros de pln_config (los 14 del legacy más 7 que allá estaban fijos en los SP), conceptos y opciones de fórmula; y, si el Programa PLANIFICACOMPRAS ya existe,
    /// sus permisos VIEW / CREATE / UPDATE / DELETE asignados al rol Administrador.
    /// Idempotente: solo agrega lo que falta, nunca pisa valores ya configurados. Se invoca a mano, igual que los demás seeders
    /// (ver Program.cs, bloque de seeders).
    /// </summary>
    public static class PlanificaComprasSeeder
    {
        private const string ProgramaCode = "PLANIFICACOMPRAS";
        private const string AdministradorRoleName = "Administrador";

        // pln_config del legacy, tal cual (cod, descripción, valor, tipo, grupo, editable).
        // MESES_MINIMO figura como 'int' en el legacy pero su valor es 0.5: aquí es 'decimal'.
        private static readonly (string Code, string Desc, string Valor, string Tipo, string Grupo, bool Editable)[] Config =
        {
            ("DIAS_MES", "Días por mes para consumo diario", "30", "int", "Consumo", true),
            ("FACTOR_COLCHON_DEFAULT", "% colchón por defecto", "20", "decimal", "Punto pedido", true),
            ("FALLBACK_STOCK_PLT", "Fallback a Stock_Plt_Art si no hay cierre (S/N)", "S", "char", "Stock", true),
            ("MESES_COBERTURA", "Meses de cobertura stock máximo", "2", "int", "Stock máx", true),
            ("MESES_HISTORIA", "Meses de historia para consumo", "12", "int", "Consumo", true),
            ("MESES_MINIMO", "Meses de consumo para stock mínimo", "0.5", "decimal", "Stock mín", true),
            ("NIVEL_SERVICIO", "Nivel de servicio para SS (0-1)", "0.95", "decimal", "Stock seg", true),
            ("NUM_COMPRAS_LT", "Número de compras para lead time", "10", "int", "Lead time", true),
            ("POLITICA_OUTLIER", "Política de outliers (A/B/C/D)", "C", "char", "Lead time", true),
            ("USAR_CIERRE", "Usar fn_cargacierre para stock (S/N)", "S", "char", "Stock", true),
            ("Z_90", "Valor Z para 90%", "1.2816", "decimal", "Stock seg", false),
            ("Z_95", "Valor Z para 95%", "1.6449", "decimal", "Stock seg", false),
            ("Z_97_5", "Valor Z para 97.5%", "1.9600", "decimal", "Stock seg", false),
            ("Z_99", "Valor Z para 99%", "2.3263", "decimal", "Stock seg", false),

            // Valores que en el legacy estaban fijos dentro de los SP (30 días, familia 50) o en log_sic_parametros (factores ABC).
            ("LEAD_TIME_DEFAULT_DIAS", "Lead time (días) cuando el artículo no tiene real ni pactado", "30", "int", "Lead time", true),
            ("FACTOR_STK_MAX_A", "Factor de stock máximo clase A (fórmula SM opción A)", "0.75", "decimal", "Stock máx", true),
            ("FACTOR_STK_MAX_B", "Factor de stock máximo clase B (fórmula SM opción A)", "1.00", "decimal", "Stock máx", true),
            ("FACTOR_STK_MAX_C", "Factor de stock máximo clase C (fórmula SM opción A)", "1.50", "decimal", "Stock máx", true),
            ("FAMILIAS_EXCLUIDAS", "Familias que nunca se planifican (códigos separados por coma)", "50", "string", "Artículos", true),
            ("ABC_CORTE_A", "Clase A: % acumulado del valor consumido hasta el que se clasifica como A", "80", "decimal", "ABC", true),
            ("ABC_CORTE_B", "Clase B: % acumulado del valor consumido hasta el que se clasifica como B (el resto es C)", "95", "decimal", "ABC", true),
        };

        private static readonly (string Code, string Name)[] Conceptos =
        {
            ("CP", "Consumo promedio mensual"),
            ("LT", "Lead time"),
            ("PP", "Punto de pedido"),
            ("SM", "Stock máximo"),
        };

        private static readonly (string Concepto, string Opcion, string Desc, string Formula, bool Activa)[] Opciones =
        {
            ("CP", "A", "Mayor entre el promedio de 3 y de 12 meses", "MAX(prom 3 meses, prom 12 meses)", true),
            ("CP", "B", "Promedio de 12 meses", "prom 12 meses", false),
            ("CP", "C", "Promedio de 3 meses", "prom 3 meses", false),

            ("LT", "A", "Lead time real; si no hay, el pactado", "real si existe; si no, pactado", true),
            ("LT", "B", "Lead time pactado", "pactado", false),
            ("LT", "C", "El mayor entre real y pactado", "MAX(real, pactado)", false),

            ("PP", "A", "Consumo diario x lead time x colchón", "consumo diario x LT x (1 + colchón%)", true),
            ("PP", "B", "Consumo diario x lead time + stock de seguridad", "consumo diario x LT + SS", false),
            ("PP", "C", "Consumo diario x lead time", "consumo diario x LT", false),

            ("SM", "A", "Consumo promedio x factor ABC", "consumo promedio x factor ABC", true),
            ("SM", "B", "Consumo promedio x meses de cobertura", "consumo promedio x meses de cobertura", false),
            ("SM", "C", "Stock máximo definido en el artículo", "stock máximo del artículo", false),
        };

        private static readonly (string Code, string Name)[] Permisos =
        {
            ("VIEW", "Consultar"),
            ("CREATE", "Crear"),
            ("UPDATE", "Modificar"),
            ("DELETE", "Eliminar"),
        };

        public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
        {
            await SeedConfigAsync(context, cancellationToken);
            await SeedFormulasAsync(context, cancellationToken);
            await SeedPermisosAsync(context, cancellationToken);
        }

        private static async Task SeedConfigAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var existentes = await context.PlaniConfigs.Select(c => c.Code).ToListAsync(ct);

            foreach (var c in Config.Where(c => !existentes.Contains(c.Code)))
            {
                context.PlaniConfigs.Add(new PlaniConfig
                {
                    Code = c.Code,
                    Descripcion = c.Desc,
                    Valor = c.Valor,
                    TipoDato = c.Tipo,
                    Grupo = c.Grupo,
                    Editable = c.Editable
                });
            }

            await context.SaveChangesAsync(ct);
        }

        private static async Task SeedFormulasAsync(ApplicationDbContext context, CancellationToken ct)
        {
            var conceptos = await context.PlaniFormulaConceptos.Select(c => c.Code).ToListAsync(ct);
            foreach (var (code, name) in Conceptos.Where(c => !conceptos.Contains(c.Code)))
            {
                var activa = Opciones.First(o => o.Concepto == code && o.Activa);
                context.PlaniFormulaConceptos.Add(new PlaniFormulaConcepto
                {
                    Code = code,
                    Name = name,
                    FormulaDefault = activa.Formula,
                    IsActive = true
                });
            }
            await context.SaveChangesAsync(ct);

            var opciones = await context.PlaniFormulaOpciones
                .Select(o => new { o.ConceptoCode, o.Code })
                .ToListAsync(ct);

            foreach (var o in Opciones.Where(o => !opciones.Any(e => e.ConceptoCode == o.Concepto && e.Code == o.Opcion)))
            {
                context.PlaniFormulaOpciones.Add(new PlaniFormulaOpcion
                {
                    ConceptoCode = o.Concepto,
                    Code = o.Opcion,
                    Descripcion = o.Desc,
                    Formula = o.Formula,
                    IsActive = o.Activa,
                    RequiereParametros = false
                });
            }
            await context.SaveChangesAsync(ct);
        }

        private static async Task SeedPermisosAsync(ApplicationDbContext context, CancellationToken ct)
        {
            // El Programa se crea desde la administración (Módulo/Submódulo de Logística); si aún no existe, se omite.
            var programa = await context.Programas.FirstOrDefaultAsync(p => p.Code == ProgramaCode, ct);
            if (programa is null) return;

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

            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == AdministradorRoleName, ct);
            if (adminRole is null) return;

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
