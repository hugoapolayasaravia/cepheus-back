using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionDetalles.Common
{
    /// <summary>
    /// Recalcula GrossAmount / IgvAmount / NetAmount de la cabecera a partir
    /// del detalle vigente. Se invoca después de crear/editar/eliminar una
    /// línea o de editar la cabecera.
    ///
    ///   Gross    = SUM(round(Quantity * UnitPrice, 2))
    ///   Descuento= round(Gross * Discount / 100, 2)      (Discount es un PORCENTAJE, 0 a 100)
    ///   Base     = Gross - Descuento
    ///   Igv      = AppliesIgv ? round(Base * IgvRate / 100, 2) : 0
    ///   Net      = Base + Igv
    /// </summary>
    internal static class CotizacionTotalesRecalculator
    {
        public static async Task RecalculateAsync(
            IUnitOfWork uow, string negocioCode, string year, string month, string code,
            CancellationToken cancellationToken)
        {
            var cotizacion = await uow.Facturacion.Transacciones.Cotizaciones.Query()
                .FirstAsync(c => c.NegocioCode == negocioCode && c.Year == year
                              && c.Month == month && c.Code == code, cancellationToken);

            var lines = await uow.Facturacion.Transacciones.CotizacionesDetalle.Query()
                .AsNoTracking()
                .Where(d => d.NegocioCode == negocioCode && d.Year == year
                         && d.Month == month && d.Code == code)
                .Select(d => new { d.Quantity, d.UnitPrice })
                .ToListAsync(cancellationToken);

            var gross = lines.Sum(l => Math.Round(l.Quantity * l.UnitPrice, 2));
            var discountAmount = Math.Round(gross * cotizacion.Discount / 100m, 2);
            var taxable = Math.Max(gross - discountAmount, 0m);
            var igv = cotizacion.AppliesIgv ? Math.Round(taxable * cotizacion.IgvRate / 100m, 2) : 0m;

            // Pretensado (PT): igual que el legacy, la cabecera suma solo el detalle de la cotización (el monto del metrado
            // vive en cada nivel y no se traslada a Sub Total / IGV / Total).
            cotizacion.GrossAmount = gross;
            cotizacion.IgvAmount = igv;
            cotizacion.NetAmount = taxable + igv;

            await uow.SaveChangesAsync(cancellationToken);
        }
    }
}
