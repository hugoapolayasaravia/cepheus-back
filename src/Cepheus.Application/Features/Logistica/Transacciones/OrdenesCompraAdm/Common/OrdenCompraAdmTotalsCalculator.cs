// Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdministracion/Common/OrdenCompraAdministracionTotalsCalculator.cs
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Comunes.PeriodosIgv.Common;
using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common
{
    /// <summary>
    /// IGV, Renta y Fonavi digitados en la cabecera (legacy: se habilitan según el tipo de documento y
    /// se respetan al grabar la cabecera). Null = calcular.
    /// </summary>
    public sealed record OrdenCompraAdmTotalesManuales(decimal? Igv, decimal? Renta, decimal? Fonavi);

    /// <summary>
    /// Totales de la Orden de Compra de Administración. Los campos que admite cada tipo de documento
    /// vienen de ComprobantePago (legacy TTipDoc: igv_tdo, nograbable_tdo, renta_tdo, fonavi_tdo,
    /// servicio_tdo, igvext_tdo):
    ///
    ///   Suma         = Σ Detalle.Total
    ///   Igv          = AffectsIgv       ? (manual ?? round(Suma × IgvPercentage / 100, 2))         : 0
    ///   RentaCompra  = AffectsIncomeTax ? (manual ?? round(Suma × WithholdingPercentage / 100, 2)) : 0
    ///   FonaviCompra = AffectsFonavi    ? (manual ?? round(Suma × FonaviPercentage / 100, 2))      : 0
    ///   Si AffectsIncomeTax Y Suma &lt;= WithholdingCap y no hay manual -> Renta = 0, Fonavi = 0
    ///   NoGravable   = IsNonTaxable       ? digitado : 0
    ///   Servicio     = IsService          ? digitado : 0
    ///   IgvExterior  = AffectsForeignIgv  ? digitado : 0
    ///   NetoCompra   = Suma
    ///   TotalCompra  = Suma + Igv + NoGravable − Renta − Fonavi + Servicio + IgvExterior
    ///
    /// Los importes manuales solo se aplican cuando se pasan (grabar la cabecera). Cualquier cambio en
    /// las líneas recalcula Igv/Renta/Fonavi (legacy: ue_actualiza_ordencompra).
    /// </summary>
    public static class OrdenCompraAdmTotalsCalculator
    {
        public static async Task RecalculateAsync(
            IUnitOfWork uow,
            OrdenCompraAdministracion orden,
            CancellationToken cancellationToken,
            OrdenCompraAdmTotalesManuales? manuales = null)
        {
            var suma = Math.Round(orden.Detalles.Sum(d => d.Total), 2, MidpointRounding.AwayFromZero);

            var control = await uow.Comunes.ControlesVentas.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            var comprobante = !string.IsNullOrWhiteSpace(orden.ComprobantePagoCode)
                ? await uow.Comunes.ComprobantesPago.Query()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Code == orden.ComprobantePagoCode, cancellationToken)
                : null;

            var afectaIgv = comprobante?.AffectsIgv ?? false;
            var afectaRenta = comprobante?.AffectsIncomeTax ?? false;
            var afectaFonavi = comprobante?.AffectsFonavi ?? false;

            var withholdingPercentage = control?.WithholdingPercentage ?? 0;
            var fonaviPercentage = control?.FonaviPercentage ?? 0;
            var withholdingCap = control?.WithholdingCap ?? 0;

            decimal igv = 0;
            if (afectaIgv)
            {
                if (manuales?.Igv is { } igvManual)
                {
                    igv = Math.Round(igvManual, 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    var igvPercentage = await PeriodoIgvRules.GetPorcentajeAsync(uow, orden.FechaEntrega, cancellationToken);
                    igv = Math.Round(suma * igvPercentage / 100m, 2, MidpointRounding.AwayFromZero);
                }
            }

            var rentaSol = afectaRenta
                ? Math.Round(suma * withholdingPercentage / 100m, 2, MidpointRounding.AwayFromZero)
                : 0;
            var fonaviSol = afectaFonavi
                ? Math.Round(suma * fonaviPercentage / 100m, 2, MidpointRounding.AwayFromZero)
                : 0;

            if (afectaRenta && suma <= withholdingCap)
            {
                rentaSol = 0;
                fonaviSol = 0;
            }

            if (afectaRenta && manuales?.Renta is { } rentaManual)
            {
                rentaSol = Math.Round(rentaManual, 2, MidpointRounding.AwayFromZero);
            }

            if (afectaFonavi && manuales?.Fonavi is { } fonaviManual)
            {
                fonaviSol = Math.Round(fonaviManual, 2, MidpointRounding.AwayFromZero);
            }

            // Los importes digitados solo existen si el tipo de documento los admite.
            if (!(comprobante?.IsNonTaxable ?? false)) orden.NoGravableCompra = 0;
            if (!(comprobante?.IsService ?? false)) orden.ServicioCompra = 0;
            if (!(comprobante?.AffectsForeignIgv ?? false)) orden.IgvExteriorCompra = 0;

            orden.NetoCompra = suma;
            orden.IgvCompra = igv;
            orden.RentaCompra = rentaSol;
            orden.FonaviCompra = fonaviSol;
            orden.TotalCompra = suma + igv + orden.NoGravableCompra - rentaSol - fonaviSol
                                + orden.ServicioCompra + orden.IgvExteriorCompra;
        }

        /// <summary>
        /// Total de la línea. El descuento es un PORCENTAJE (legacy: wDto = (cant × precio) × (dto / 100);
        /// total = round(cant × precio − wDto, 2)).
        /// </summary>
        public static decimal CalculateLineTotal(decimal cantidad, decimal precio, decimal descuentoPorcentaje)
        {
            var bruto = cantidad * precio;
            var descuento = bruto * (descuentoPorcentaje / 100m);
            return Math.Round(bruto - descuento, 2, MidpointRounding.AwayFromZero);
        }
    }
}
