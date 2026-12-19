using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common;
using Cepheus.Domain.Logistica.Catalogos;
using Cepheus.Infrastructure.Persistence.ApplicationDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Infrastructure.Persistence.Seed
{
    /// <summary>
    /// Crea el tipo de transacción "OA" (Orden de Compra de Administración) si no existe: la bandeja de
    /// aprobación y la matriz de rangos/aprobadores se configuran contra ese código. Idempotente.
    /// </summary>
    public static class OrdenCompraAdmSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
        {
            var existe = await context.TiposTransaccion
                .AnyAsync(t => t.Code == OrdenCompraAdmRules.TipoTransaccionOCA, cancellationToken);

            if (existe) return;

            context.TiposTransaccion.Add(new TipoTransaccion
            {
                Code = OrdenCompraAdmRules.TipoTransaccionOCA,
                Name = OrdenCompraAdmRules.TipoTransaccionOCANombre,
                IsActive = true
            });

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
