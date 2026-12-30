using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Comunes.PeriodosIgv.Common;
using Cepheus.Application.Features.Logistica.Transacciones.NotaIngresos.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common
{
    /// <summary>
    /// IGV, Renta, Fonavi e IGV exterior digitados en el pie (legacy w_com_reg_documentos, dw_3: se habilitan
    /// según el tipo de documento y se respetan al grabar la cabecera). Null = calcular.
    /// </summary>
    public sealed record DocumentoCompraTotalesManuales(decimal? Igv, decimal? Renta, decimal? Fonavi, decimal? IgvExterior);

    /// <summary>
    /// Totales del Documento de Compra (legacy: ue_actualiza_dw3 / ue_suma_dw3). Los importes que admite cada tipo
    /// de documento vienen de ComprobantePago (TTipDoc: igv_tdo, nograbable_tdo, renta_tdo, fonavi_tdo,
    /// servicio_tdo, igvext_tdo):
    ///
    ///   Parcial      = Σ Detalle.ParcialSol
    ///   IgvExterior  = AffectsForeignIgv ? (digitado, o round(Parcial × ForeignIgvPercentage / 100, 2) al cambiar las líneas) : 0
    ///   IgvSol       = AffectsIgv        ? (manual ?? round(Parcial × IgvPercentage(FechaEmision) / 100, 2)) : 0
    ///                  IGV e IGV exterior son excluyentes: si hay IGV exterior, IGV = 0.
    ///   RentaSol     = AffectsIncomeTax  ? (manual ?? round(Parcial × WithholdingPercentage / 100, 2))      : 0
    ///   FonaviSol    = AffectsFonavi     ? (manual ?? round(Parcial × FonaviPercentage / 100, 2))           : 0
    ///   Recibo por honorarios (02) con Parcial &lt; WithholdingCap (sin manual): Renta = 0, Fonavi = 0, NoGravable = Parcial.
    ///   Boleta (03): NoGravable = Parcial.
    ///   NoGravable   = IsNonTaxable ? digitado : 0   (es informativo: ya está dentro del parcial)
    ///   Servicio     = IsService    ? digitado : 0
    ///   TotalSol     = Parcial + Igv − Renta − Fonavi + Servicio + IgvExterior
    ///                  (el legacy NO suma el No Gravable al total).
    /// </summary>
    public static class DocumentoCompraTotalsCalculator
    {
        public static async Task RecalculateAsync(
            IUnitOfWork uow, DocumentoCompra doc, CancellationToken cancellationToken,
            DocumentoCompraTotalesManuales? manuales = null)
        {
            var parcial = Math.Round(doc.Detalles.Sum(d => d.ParcialSol), 2, MidpointRounding.AwayFromZero);

            var control = await uow.Comunes.ControlesVentas.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            var comprobante = await uow.Comunes.ComprobantesPago.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == doc.ComprobantePagoCode, cancellationToken);

            var afectaIgv = comprobante?.AffectsIgv ?? false;
            var afectaRenta = comprobante?.AffectsIncomeTax ?? false;
            var afectaFonavi = comprobante?.AffectsFonavi ?? false;
            var afectaIgvExterior = comprobante?.AffectsForeignIgv ?? false;

            var withholdingPercentage = control?.WithholdingPercentage ?? 0;
            var fonaviPercentage = control?.FonaviPercentage ?? 0;
            var withholdingCap = control?.WithholdingCap ?? 0;
            var igvExteriorPercentage = control?.ForeignIgvPercentage ?? 0;

            // IGV exterior: lo digitado manda al grabar la cabecera; al cambiar las líneas se recalcula.
            decimal igvExterior = 0;
            if (afectaIgvExterior)
            {
                if (manuales?.IgvExterior is { } extManual)
                {
                    igvExterior = Math.Round(extManual, 2, MidpointRounding.AwayFromZero);
                }
                else if (doc.IgvExteriorSol > 0 && igvExteriorPercentage > 0)
                {
                    igvExterior = Math.Round(parcial * igvExteriorPercentage / 100m, 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    igvExterior = doc.IgvExteriorSol;
                }
            }

            decimal igv = 0;
            if (afectaIgv && igvExterior == 0)
            {
                if (manuales?.Igv is { } igvManual)
                {
                    igv = Math.Round(igvManual, 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    var igvPercentage = await PeriodoIgvRules.GetPorcentajeAsync(uow, doc.FechaEmision, cancellationToken);
                    igv = Math.Round(parcial * igvPercentage / 100m, 2, MidpointRounding.AwayFromZero);
                }
            }

            var renta = afectaRenta
                ? Math.Round(parcial * withholdingPercentage / 100m, 2, MidpointRounding.AwayFromZero)
                : 0;
            var fonavi = afectaFonavi
                ? Math.Round(parcial * fonaviPercentage / 100m, 2, MidpointRounding.AwayFromZero)
                : 0;

            var esHonorarios = doc.ComprobantePagoCode == NotaIngresoRules.ComprobanteHonorarios;
            var bajoTope = esHonorarios && parcial < withholdingCap;
            if (bajoTope)
            {
                renta = 0;
                fonavi = 0;
            }

            if (afectaRenta && manuales?.Renta is { } rentaManual)
            {
                renta = Math.Round(rentaManual, 2, MidpointRounding.AwayFromZero);
            }

            if (afectaFonavi && manuales?.Fonavi is { } fonaviManual)
            {
                fonavi = Math.Round(fonaviManual, 2, MidpointRounding.AwayFromZero);
            }

            // Los importes digitados solo existen si el tipo de documento los admite.
            if (doc.ComprobantePagoCode == DocumentoCompraRules.ComprobanteBoleta || bajoTope)
            {
                doc.NoGravableSol = parcial;
            }
            else if (!(comprobante?.IsNonTaxable ?? false))
            {
                doc.NoGravableSol = 0;
            }

            if (!(comprobante?.IsService ?? false)) doc.ServicioSol = 0;

            doc.ParcialSol = parcial;
            doc.IgvSol = igv;
            doc.RentaSol = renta;
            doc.FonaviSol = fonavi;
            doc.IgvExteriorSol = igvExterior;
            doc.TotalSol = parcial + igv - renta - fonavi + doc.ServicioSol + igvExterior;

            // Documento en dólares: el total en dólares es el total en soles entre el tipo de cambio (venta) del documento
            // (legacy TotalD_dco, usado al cancelar con cheques en dólares). En soles queda en 0.
            doc.TotalDol = await CalcularTotalDolAsync(uow, doc, cancellationToken);
        }

        /// <summary>Total en dólares = total en soles / TC venta de TipoCambioFecha (0 en soles; sin TC conserva el valor previo).</summary>
        public static async Task<decimal> CalcularTotalDolAsync(
            IUnitOfWork uow, DocumentoCompra doc, CancellationToken cancellationToken)
        {
            if (!NotaIngresoRules.EsDolar(doc.MonedaCode))
            {
                return 0m;
            }

            if (doc.TipoCambioFecha is { } tcFecha)
            {
                var tc = await uow.Comunes.TiposCambio.Query().AsNoTracking()
                    .Where(x => x.MonedaCode == doc.MonedaCode && x.Date == tcFecha).Select(x => x.SellRate).FirstOrDefaultAsync(cancellationToken);
                if (tc > 0)
                {
                    return Math.Round(doc.TotalSol / tc, 2, MidpointRounding.AwayFromZero);
                }
            }

            return doc.TotalDol;
        }

        public static decimal CalculateLineTotal(decimal cantidad, decimal precio)
            => Math.Round(cantidad * precio, 2, MidpointRounding.AwayFromZero);
    }
}
