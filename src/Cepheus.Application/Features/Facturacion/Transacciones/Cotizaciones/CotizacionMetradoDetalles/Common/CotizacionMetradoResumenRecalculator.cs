using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionMetradoDetalles.Common
{
    /// <summary>
    /// Recalcula LinealMeters/TotalVaults/TotalMeters (y sus copias "Alt",
    /// ver nota en CotizacionMetradoResumen) del nivel a partir de su
    /// detalle vigente. Confirmado contra ue_set_calcula_metrado del código
    /// fuente original:
    ///   LinealMeters = SUM(detalle.TotalMaterial) * nivel.Quantity
    ///   TotalVaults  = SUM(detalle.QuantityB)      * nivel.Quantity
    ///   TotalMeters  = SUM(detalle.Area)           * nivel.Quantity
    ///   TotalVaultsAlt = TotalVaults  (copia; cantidades físicas, no
    ///                     dependen de moneda, ver nota en la entidad)
    ///   TotalMetersAlt = TotalMeters  (copia, ídem)
    ///
    /// NO recalcula TotalPrice/PricePerM2 (ni sus "Alt"): esas dependen del
    /// DataWindow dw_lst_metrodo_nivel, cuyo SQL no se ha confirmado
    /// todavía — quedan como las ingresa quien llama, igual que antes.
    /// </summary>
    internal static class CotizacionMetradoResumenRecalculator
    {
        /// <summary>Tras cambiar líneas del nivel: reprecia con la lista de la zona y recalcula totales del nivel y de la cabecera.</summary>
        public static Task RecalculateAsync(
            IUnitOfWork uow, string negocioCode, string year, string month, string code, int levelNumber,
            CancellationToken cancellationToken)
            => CotizacionMetradoMotor.RecalcularNivelAsync(uow, negocioCode, year, month, code, levelNumber, true, false, cancellationToken);
    }
}
