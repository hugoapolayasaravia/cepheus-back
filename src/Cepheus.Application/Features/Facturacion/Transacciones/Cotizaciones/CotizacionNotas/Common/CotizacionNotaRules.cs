using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Facturacion.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.Common
{
    internal static class CotizacionNotaRules
    {
        /// <summary>Las notas solo se modifican mientras la cotización está Pendiente y es modificable.</summary>
        public static async Task EnsureEditableAsync(
            IUnitOfWork uow, string negocio, string year, string month, string code, CancellationToken ct)
        {
            var cot = await uow.Facturacion.Transacciones.Cotizaciones.Query().AsNoTracking()
                .Where(c => c.NegocioCode == negocio && c.Year == year && c.Month == month && c.Code == code)
                .Select(c => new { c.Status, c.IsEditable })
                .FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{year}/{month}/{code} no encontrada.");

            if (cot.Status != EstadoCotizacion.Pendiente || !cot.IsEditable)
                throw new InvalidOperationException("Solo se pueden modificar las notas de una cotización Pendiente y modificable.");
        }
    }
}
