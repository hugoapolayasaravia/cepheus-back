using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using Cepheus.Application.Features.Comunes.PeriodosIgv.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.CopiarCotizacion
{
    /// <summary>
    /// Recotizar / Copiar (ue_set_btn_cot_dw / ue_set_btn_cop_dw). Genera una cotización nueva Pendiente con año/mes de hoy,
    /// copiando cabecera, detalle, notas y metrado. Recotizar guarda la referencia a la original (se imprime «Cot.Orig Nº»);
    /// Copiar no. La tasa de IGV (y el IGV de las líneas de metrado) se toman de la fecha de hoy; los precios no se recalculan.
    /// </summary>
    public class CopiarCotizacionCommandHandler : IRequestHandler<CopiarCotizacionCommand, CotizacionResponse>
    {
        private readonly IUnitOfWork _uow;

        public CopiarCotizacionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CotizacionResponse> Handle(CopiarCotizacionCommand request, CancellationToken ct)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();
            var recotiza = string.Equals(request.Mode, "Recotizacion", StringComparison.OrdinalIgnoreCase);

            var o = await _uow.Facturacion.Transacciones.Cotizaciones.Query().AsNoTracking()
                .FirstOrDefaultAsync(c => c.NegocioCode == negocio && c.Year == request.Year
                                       && c.Month == request.Month && c.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            var detalles = await _uow.Facturacion.Transacciones.CotizacionesDetalle.Query().AsNoTracking()
                .Where(d => d.NegocioCode == negocio && d.Year == o.Year && d.Month == o.Month && d.Code == code).ToListAsync(ct);
            var notas = await _uow.Facturacion.Transacciones.CotizacionesNotas.Query().AsNoTracking()
                .Where(d => d.NegocioCode == negocio && d.Year == o.Year && d.Month == o.Month && d.Code == code).ToListAsync(ct);
            var niveles = await _uow.Facturacion.Transacciones.CotizacionesMetradoResumen.Query().AsNoTracking()
                .Where(d => d.NegocioCode == negocio && d.Year == o.Year && d.Month == o.Month && d.Code == code).ToListAsync(ct);
            var lineas = await _uow.Facturacion.Transacciones.CotizacionesMetradoDetalle.Query().AsNoTracking()
                .Where(d => d.NegocioCode == negocio && d.Year == o.Year && d.Month == o.Month && d.Code == code).ToListAsync(ct);

            var hoy = DateTime.Today;
            var year = hoy.Year.ToString();
            var month = hoy.Month.ToString().PadLeft(2, '0');
            var igv = await PeriodoIgvRules.GetPorcentajeAsync(_uow, hoy, ct);

            for (var intento = 1; intento <= 3; intento++)
            {
                var nuevoCode = await NextCodeAsync(negocio, year, ct);
                var n = new Cotizacion
                {
                    NegocioCode = negocio, Year = year, Month = month, Code = nuevoCode,
                    VendedorCode = o.VendedorCode, Date = hoy, CurrencyCode = o.CurrencyCode,
                    FormaPagoVentaCode = o.FormaPagoVentaCode, TecnicoCode = o.TecnicoCode,
                    AppliesIgv = true, Discount = o.Discount, GlobalVolume = o.GlobalVolume,
                    IsEditable = true, Type = recotiza ? TipoCotizacion.Recotizacion : TipoCotizacion.Copia,
                    MetradoCalculationSystem = o.MetradoCalculationSystem, WorkDurationMonths = o.WorkDurationMonths,
                    ClienteCode = o.ClienteCode, Ruc = o.Ruc, ClientName = o.ClientName, ClientAddress = o.ClientAddress,
                    ClientAddressUbigeoCode = o.ClientAddressUbigeoCode, ObraCode = o.ObraCode, WorkName = o.WorkName,
                    ProjectStatus = o.ProjectStatus, WorkAddressUbigeoCode = o.WorkAddressUbigeoCode, WorkAddress = o.WorkAddress,
                    ContactName = o.ContactName, ContactPhone = o.ContactPhone, ContactEmail = o.ContactEmail,
                    Reference = o.Reference, StartDate = o.StartDate, EndDate = o.EndDate, DispatchDate = o.DispatchDate,
                    FleteCode = o.FleteCode, IgvRate = igv, ProcessDate = DateTime.UtcNow,
                    GrossAmount = o.GrossAmount, IgvAmount = o.IgvAmount, NetAmount = o.NetAmount,
                    Status = EstadoCotizacion.Pendiente, IsPrinted = false, Observations = o.Observations,
                    SlabSystemCode = o.SlabSystemCode, ProjectDesigner = o.ProjectDesigner, CaptureSourceCode = o.CaptureSourceCode, ClientTypeCode = o.ClientTypeCode, ClientClassCode = o.ClientClassCode, PurchaseAcceptedCode = o.PurchaseAcceptedCode, PurchaseRejectedCode = o.PurchaseRejectedCode, PrintTemplateCode = o.PrintTemplateCode,
                    OriginNegocioCode = recotiza ? o.NegocioCode : null,
                    OriginYear = recotiza ? o.Year : null,
                    OriginMonth = recotiza ? o.Month : null,
                    OriginCode = recotiza ? o.Code : null
                };
                await _uow.Facturacion.Transacciones.Cotizaciones.AddAsync(n, ct);

                foreach (var d in detalles)
                    await _uow.Facturacion.Transacciones.CotizacionesDetalle.AddAsync(new CotizacionDetalle
                    {
                        NegocioCode = negocio, Year = year, Month = month, Code = nuevoCode,
                        ProductoTipoCode = d.ProductoTipoCode, ProductoCode = d.ProductoCode, UnitCode = d.UnitCode,
                        Quantity = d.Quantity, UnitPrice = d.UnitPrice, Observations = d.Observations, Order = d.Order,
                        DeliveredQuantity = 0
                    }, ct);

                foreach (var x in notas)
                    await _uow.Facturacion.Transacciones.CotizacionesNotas.AddAsync(new CotizacionNota
                    {
                        NegocioCode = negocio, Year = year, Month = month, Code = nuevoCode,
                        Description = x.Description, Option = x.Option
                    }, ct);

                foreach (var r in niveles)
                    await _uow.Facturacion.Transacciones.CotizacionesMetradoResumen.AddAsync(new CotizacionMetradoResumen
                    {
                        NegocioCode = negocio, Year = year, Month = month, Code = nuevoCode, LevelNumber = r.LevelNumber,
                        LevelName = r.LevelName, AlturaLosaCode = r.AlturaLosaCode, OverloadOrShortage = r.OverloadOrShortage,
                        LinealMeters = r.LinealMeters, TotalVaults = r.TotalVaults, TotalMeters = r.TotalMeters,
                        TotalPrice = r.TotalPrice, PricePerM2 = r.PricePerM2, Quantity = r.Quantity,
                        BuildingLevel = r.BuildingLevel, HasTransport = r.HasTransport,
                        TotalVaultsAlt = r.TotalVaultsAlt, TotalMetersAlt = r.TotalMetersAlt,
                        TotalPriceAlt = r.TotalPriceAlt, PricePerM2Alt = r.PricePerM2Alt,
                        HasMinPrice = r.HasMinPrice, MinTotal = r.MinTotal, MinTotalAlt = r.MinTotalAlt,
                        MinTotalB = r.MinTotalB, MinTotalAltB = r.MinTotalAltB,
                        HasTransportB = r.HasTransportB, HasMinPriceB = r.HasMinPriceB
                    }, ct);

                foreach (var l in lineas)
                    await _uow.Facturacion.Transacciones.CotizacionesMetradoDetalle.AddAsync(new CotizacionMetradoDetalle
                    {
                        NegocioCode = negocio, Year = year, Month = month, Code = nuevoCode, LevelNumber = l.LevelNumber,
                        Order = l.Order, ProductoTipoCode = l.ProductoTipoCode, ProductoCode = l.ProductoCode,
                        PanelCode = l.PanelCode, Times = l.Times, InnerLength = l.InnerLength, OuterLength = l.OuterLength,
                        Support = l.Support, Quantity = l.Quantity, TotalMaterial = l.TotalMaterial, VaultCount = l.VaultCount,
                        WastePercentage = l.WastePercentage, Row = l.Row, QuantityB = l.QuantityB, Support2 = l.Support2,
                        Width = l.Width, Area = l.Area, MaterialPrice = l.MaterialPrice, MaterialIgv = igv,
                        TransportPrice = l.TransportPrice, VaultPrice = l.VaultPrice, VaultTotalPrice = l.VaultTotalPrice,
                        MaterialPriceAlt = l.MaterialPriceAlt, TransportPriceAlt = l.TransportPriceAlt,
                        VaultPriceAlt = l.VaultPriceAlt, VaultTotalPriceAlt = l.VaultTotalPriceAlt, SortOrder = l.SortOrder,
                        PolystyrenePrice = l.PolystyrenePrice, PolystyreneTotalPrice = l.PolystyreneTotalPrice,
                        PolystyrenePriceAlt = l.PolystyrenePriceAlt, PolystyreneTotalPriceAlt = l.PolystyreneTotalPriceAlt,
                        Widening = l.Widening, SupportP = l.SupportP, WastePercentageP = l.WastePercentageP,
                        QuantityP = l.QuantityP, Anchorage = l.Anchorage, Spacing = l.Spacing
                    }, ct);

                try
                {
                    await _uow.SaveChangesAsync(ct);
                }
                catch (DbUpdateException) when (intento < 3)
                {
                    // Otro usuario tomó el mismo correlativo: se reintenta con el siguiente.
                    continue;
                }

                // Totales con el IGV de hoy (en PT incluye el metrado).
                await Cepheus.Application.Features.Facturacion.Transacciones.CotizacionDetalles.Common.CotizacionTotalesRecalculator
                    .RecalculateAsync(_uow, negocio, year, month, nuevoCode, ct);

                var recargada = await _uow.Facturacion.Transacciones.Cotizaciones.Query().AsNoTracking()
                    .FirstAsync(c => c.NegocioCode == negocio && c.Year == year && c.Month == month && c.Code == nuevoCode, ct);
                return CotizacionMapper.Map(recargada);
            }
            throw new InvalidOperationException("No se pudo generar el correlativo de la nueva cotización. Intente nuevamente.");
        }

        /// <summary>Correlativo como el legacy (fn_NuevaCotizacion).</summary>
        private async Task<string> NextCodeAsync(string negocio, string year, CancellationToken ct)
        {
            var q = _uow.Facturacion.Transacciones.Cotizaciones.Query().Where(c => c.Year == year);
            if (negocio == "PT") q = q.Where(c => c.NegocioCode == "PT");
            var last = await q.OrderByDescending(c => c.Code).Select(c => c.Code).FirstOrDefaultAsync(ct);
            var next = last is not null && int.TryParse(last, out var n) ? n + 1 : 1;
            return next.ToString().PadLeft(8, '0');
        }
    }
}
