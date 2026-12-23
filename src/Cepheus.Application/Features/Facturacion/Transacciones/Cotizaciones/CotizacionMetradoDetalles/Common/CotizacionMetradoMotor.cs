using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionDetalles.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionMetradoDetalles.Common
{
    /// <summary>
    /// Motor del metrado de Pretensado (PT). Replica del legacy:
    ///  - ct_ActualizaPrecioscotizacionmetrado: precios por línea desde DPrecioProductos (zona de la cotización),
    ///    en las dos listas «adelantado» (moneda 'S') y «crédito» (moneda 'D'); el transporte de viguetas depende
    ///    del nivel (HasTransport) y el de bovedillas/poliestireno de HasTransportB.
    ///  - ue_set_calcula_metrado + dw_lst_metrodo_nivel: ml/bovedillas/m² del nivel (por la cantidad del nivel),
    ///    monto del nivel (Total_Pre, Total_PreD) y precio por m².
    /// </summary>
    internal static class CotizacionMetradoMotor
    {
        // dbo.Apoyo_Vigueta (plantilla 1) y dbo.Apoyo_Vigueta_v2 (plantilla 2) y dbo.Filas
        public static decimal ApoyoV1(decimal l) => l >= 0 && l <= 5.99m ? 0.20m : l >= 6 && l <= 6.99m ? 0.25m : l >= 7 ? 0.30m : 0m;
        public static decimal ApoyoV2(decimal l) => l >= 0 && l <= 5.5m ? 0.20m : l >= 5.51m ? 0.30m : 0m;
        public static decimal Filas(decimal x)
        {
            var f = Math.Abs(Math.Floor(x) - x);
            if (f == 0) return x;
            if (f <= 0.5m) return x + (0.5m - f);
            return Math.Ceiling(x);
        }

        /// <summary>
        /// Recalcula un nivel. <paramref name="repreciar"/>: vuelve a traer los precios de la lista de la zona.
        /// <paramref name="geometria"/>: además recalcula apoyo/filas/cantidad con los datos de la altura de losa
        /// (equivale al «Actualizar precios» del legacy).
        /// </summary>
        public static async Task RecalcularNivelAsync(
            IUnitOfWork uow, string negocio, string year, string month, string code, int level,
            bool repreciar, bool geometria, CancellationToken ct, bool totalesCabecera = true)
        {
            var cot = await uow.Facturacion.Transacciones.Cotizaciones.Query().AsNoTracking()
                .FirstAsync(c => c.NegocioCode == negocio && c.Year == year && c.Month == month && c.Code == code, ct);

            var resumen = await uow.Facturacion.Transacciones.CotizacionesMetradoResumen.Query()
                .FirstOrDefaultAsync(r => r.NegocioCode == negocio && r.Year == year && r.Month == month
                                       && r.Code == code && r.LevelNumber == level, ct);
            if (resumen is null) return;

            var lines = await uow.Facturacion.Transacciones.CotizacionesMetradoDetalle.Query()
                .Where(d => d.NegocioCode == negocio && d.Year == year && d.Month == month
                         && d.Code == code && d.LevelNumber == level)
                .ToListAsync(ct);

            var altura = await uow.Facturacion.Catalogos.AlturasLosa.Query().AsNoTracking()
                .FirstOrDefaultAsync(a => a.Code == resumen.AlturaLosaCode, ct);

            var igvPct = cot.AppliesIgv ? cot.IgvRate : 0m;

            if (repreciar && lines.Count > 0)
            {
                var precios = await uow.Facturacion.Catalogos.PreciosProducto.Query().AsNoTracking()
                    .Where(p => p.FleteCode == cot.FleteCode)
                    .ToListAsync(ct);

                (decimal monto, decimal transp) Buscar(string? tipo, string? prd, string moneda)
                {
                    if (tipo is null || prd is null) return (0m, 0m);
                    var p = precios.FirstOrDefault(x => x.ProductoTipoCode == tipo && x.ProductoCode == prd && x.CurrencyCode == moneda);
                    return p is null ? (0m, 0m) : (p.Amount, p.TransportAmount);
                }

                var bovS = Buscar(altura?.ProductoTipoCode, altura?.ProductoCode, "S");
                var bovD = Buscar(altura?.ProductoTipoCode, altura?.ProductoCode, "D");
                var polS = Buscar(altura?.PolystyreneProductoTipoCode, altura?.PolystyreneProductoCode, "S");
                var polD = Buscar(altura?.PolystyreneProductoTipoCode, altura?.PolystyreneProductoCode, "D");

                foreach (var d in lines)
                {
                    var vS = Buscar(d.ProductoTipoCode, d.ProductoCode, "S");
                    var vD = Buscar(d.ProductoTipoCode, d.ProductoCode, "D");

                    d.MaterialPrice = vS.monto;
                    d.TransportPrice = resumen.HasTransport ? vS.transp : 0m;
                    d.MaterialPriceAlt = vD.monto;
                    d.TransportPriceAlt = resumen.HasTransport ? vD.transp : 0m;

                    d.VaultPrice = bovS.monto;
                    d.VaultTotalPrice = resumen.HasTransportB ? bovS.transp : 0m;
                    d.VaultPriceAlt = bovD.monto;
                    d.VaultTotalPriceAlt = resumen.HasTransportB ? bovD.transp : 0m;

                    d.PolystyrenePrice = polS.monto;
                    d.PolystyreneTotalPrice = resumen.HasTransportB ? polS.transp : 0m;
                    d.PolystyrenePriceAlt = polD.monto;
                    d.PolystyreneTotalPriceAlt = resumen.HasTransportB ? polD.transp : 0m;

                    d.MaterialIgv = igvPct;

                    if (geometria && altura is not null)
                    {
                        d.Support2 = altura.Value;
                        d.WastePercentage = altura.Width;
                        d.SupportP = altura.PolystyreneValue;
                        d.WastePercentageP = altura.PolystyreneWidth;
                        var v1 = cot.MetradoCalculationSystem == SistemaCalculoMetrado.V1;
                        d.Support = v1 ? ApoyoV2(d.InnerLength) : ApoyoV1(d.InnerLength);
                        if (v1 && d.Spacing > 0)
                            d.Row = Filas((d.Width - 0.1m) / d.Spacing);
                        CotizacionMetradoDetalleCalculator.Apply(d, cot.MetradoCalculationSystem);
                    }
                }
                await uow.SaveChangesAsync(ct);
            }

            // ── Totales del nivel (ue_set_calcula_metrado) ──
            var qty = resumen.Quantity;
            var sumMl = lines.Sum(l => l.TotalMaterial);
            var sumBov = lines.Sum(l => l.QuantityB);
            var sumArea = lines.Sum(l => l.Area);
            resumen.LinealMeters = sumMl * qty;
            resumen.TotalVaults = sumBov * qty;
            resumen.TotalMeters = sumArea * qty;
            resumen.TotalVaultsAlt = resumen.TotalVaults;
            resumen.TotalMetersAlt = resumen.TotalMeters;

            if (!resumen.HasMinPrice) { resumen.MinTotal = 0; resumen.MinTotalAlt = 0; }
            if (!resumen.HasMinPriceB) { resumen.MinTotalB = 0; resumen.MinTotalAltB = 0; }

            // ── Monto del nivel (dw_lst_metrodo_nivel: total_general / total_generald), por UNA unidad de nivel ──
            decimal Pct(decimal x, decimal igv) => x + x * (igv / 100m);
            var igvNivel = lines.Count > 0 ? lines[0].MaterialIgv : igvPct;

            decimal Vigas(Func<CotizacionMetradoDetalle, decimal> precio)
            {
                decimal total = 0;
                foreach (var prd in new[] { "0001", "0002", "0003", "0004", "0005" })
                {
                    var g = lines.Where(l => l.ProductoCode == prd).ToList();
                    if (g.Count == 0) continue;
                    var subtotal = g.Sum(l => l.TotalMaterial);
                    var promedio = g.Sum(l => Pct(precio(l), l.MaterialIgv)) / g.Count;
                    total += subtotal * promedio;
                }
                return total;
            }
            decimal Promedio(Func<CotizacionMetradoDetalle, decimal> f) => lines.Count == 0 ? 0m : lines.Average(l => Pct(f(l), l.MaterialIgv));

            var totVigas = Vigas(l => l.MaterialPrice + l.TransportPrice);
            var totVigasD = Vigas(l => l.MaterialPriceAlt + l.TransportPriceAlt);
            var totBov = sumBov * Promedio(l => l.VaultPrice + l.VaultTotalPrice);
            var totBovD = sumBov * Promedio(l => l.VaultPriceAlt + l.VaultTotalPriceAlt);
            var totPol = lines.Sum(l => l.QuantityP) * Promedio(l => l.PolystyrenePrice + l.PolystyreneTotalPrice);

            var totalS = totVigas + totBov + totPol + Pct(resumen.MinTotal, igvNivel) + Pct(resumen.MinTotalB, igvNivel);
            // En la lista «crédito» el legacy no suma poliestireno (total_generald).
            var totalD = totVigasD + totBovD + Pct(resumen.MinTotalAlt, igvNivel) + Pct(resumen.MinTotalAltB, igvNivel);

            resumen.TotalPrice = Math.Round(totalS, 2);
            resumen.TotalPriceAlt = Math.Round(totalD, 2);
            resumen.PricePerM2 = sumArea > 0 ? Math.Round(resumen.TotalPrice / sumArea, 2) : 0m;
            resumen.PricePerM2Alt = sumArea > 0 ? Math.Round(resumen.TotalPriceAlt / sumArea, 2) : 0m;

            await uow.SaveChangesAsync(ct);

            if (totalesCabecera)
                await CotizacionTotalesRecalculator.RecalculateAsync(uow, negocio, year, month, code, ct);
        }

        public static async Task RecalcularTodosAsync(
            IUnitOfWork uow, string negocio, string year, string month, string code, bool repreciar, bool geometria, CancellationToken ct)
        {
            var niveles = await uow.Facturacion.Transacciones.CotizacionesMetradoResumen.Query().AsNoTracking()
                .Where(r => r.NegocioCode == negocio && r.Year == year && r.Month == month && r.Code == code)
                .Select(r => r.LevelNumber).ToListAsync(ct);
            foreach (var n in niveles)
                await RecalcularNivelAsync(uow, negocio, year, month, code, n, repreciar, geometria, ct, totalesCabecera: false);
            await CotizacionTotalesRecalculator.RecalculateAsync(uow, negocio, year, month, code, ct);
        }
    }
}
