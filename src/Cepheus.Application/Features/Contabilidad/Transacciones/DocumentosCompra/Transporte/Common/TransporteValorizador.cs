using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Contabilidad.Transacciones;
using Cepheus.Domain.Facturacion.Catalogos;
using Cepheus.Domain.Facturacion.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.Common
{
    /// <summary>
    /// Arma las líneas del documento de compra de un transportista a partir de una guía de remisión de venta
    /// (legacy: ad_fac_guias_transporte + ue_carga_detalle_transportistas + ue_pasa_guia).
    /// Todo en soles.
    /// </summary>
    public static class TransporteValorizador
    {
        /// <summary>Tipo de producto que representa el servicio de transporte (legacy codigo_tpr = '07').</summary>
        public const string ProductoTransporte = "07";

        /// <summary>Flete cuyo monto se digita en la guía (legacy codigo_fle = '05' -> monto_fle de la guía).</summary>
        public const string FleteMontoEnGuia = "05";

        /// <summary>
        /// Cliente cuya cuenta de transporte sale de otro producto de la misma guía
        /// (legacy: CASE codigo_cli WHEN '04221' THEN fn_Cta_Transporte).
        /// </summary>
        public const string ClienteCuentaDeOtroProducto = "04221";

        public const int DetalleMax = 50;

        public class LineaTransporte
        {
            public string CuentaContableCode { get; set; } = default!;
            public string Detalle { get; set; } = default!;
            public decimal Cantidad { get; set; }
            public decimal PrecioSol { get; set; }
            public string UnidadMedidaCode { get; set; } = default!;
            public string PlantaCode { get; set; } = default!;
            public string GuiaNumber { get; set; } = default!;
            public string ProductoTipoCode { get; set; } = default!;
            public string ProductoCode { get; set; } = default!;
        }

        public static async Task<List<LineaTransporte>> BuildAsync(
            IUnitOfWork uow, string guiaNumber, CancellationToken cancellationToken)
        {
            var guia = await uow.Facturacion.Transacciones.GuiasRemisionVenta.Query()
                .AsNoTracking()
                .Include(g => g.Detalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(g => g.Number == guiaNumber, cancellationToken)
                ?? throw new KeyNotFoundException($"La guía {guiaNumber} no existe.");

            if (guia.Detalles.Count == 0)
            {
                throw new InvalidOperationException("Guia no presenta productos ...");
            }

            // Legacy ue_pasa_guia: los productos de transporte de una venta (o los demás de un traslado)
            // deben tener cuenta de transporte.
            foreach (var d in guia.Detalles)
            {
                var exige = (d.ProductoTipoCode == ProductoTransporte && guia.Motive == MotivoGuiaRemisionVenta.Venta)
                            || (d.ProductoTipoCode != ProductoTransporte && guia.Motive == MotivoGuiaRemisionVenta.Traslado);
                if (exige && string.IsNullOrWhiteSpace(d.Producto.TransportAccountCode))
                {
                    throw new InvalidOperationException($"Productos en Guia {guia.Number} no tienen cuenta");
                }
            }

            string? cuentaOtroProducto = null;
            if (guia.ClienteCode == ClienteCuentaDeOtroProducto)
            {
                cuentaOtroProducto = guia.Detalles
                    .Where(d => d.ProductoTipoCode != ProductoTransporte && !string.IsNullOrWhiteSpace(d.Producto.TransportAccountCode))
                    .Select(d => d.Producto.TransportAccountCode!.Trim())
                    .OrderBy(c => c)
                    .FirstOrDefault();
            }

            var lineas = new List<LineaTransporte>();
            foreach (var d in guia.Detalles.Where(x => x.ProductoTipoCode == ProductoTransporte).OrderBy(x => x.Line))
            {
                var cuenta = (cuentaOtroProducto ?? d.Producto.TransportAccountCode ?? string.Empty).Trim().ToUpperInvariant();
                if (cuenta.Length == 0)
                {
                    throw new InvalidOperationException("Cta. en Blanco. ...");
                }

                if (d.Quantity == 0)
                {
                    throw new InvalidOperationException($"Cantidad Errada ...{cuenta}");
                }

                var cuentaEntidad = await uow.Contabilidad.Maestros.CuentasContables.Query()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Code == cuenta, cancellationToken)
                    ?? throw new InvalidOperationException($"Cuenta no existe. ... {cuenta}");

                var unidad = (d.Producto.UnitCode ?? string.Empty).Trim().ToUpperInvariant();
                if (unidad.Length == 0)
                {
                    throw new InvalidOperationException("Unidad de Medida en Blanco. ...");
                }

                var unidadExiste = await uow.Logistica.Catalogos.UnidadesMedida.Query()
                    .AnyAsync(u => u.Code == unidad, cancellationToken);
                if (!unidadExiste)
                {
                    throw new InvalidOperationException(
                        $"La unidad de medida {unidad} del producto {d.ProductoTipoCode}{d.ProductoCode} no existe en Compras.");
                }

                var precio = guia.FleteCode == FleteMontoEnGuia
                    ? guia.FleteAmount
                    : await GetTarifaAsync(uow, guia.FleteCode, guia.PlantCode, d.ProductoTipoCode, d.ProductoCode,
                        guia.TransportistaCode, cancellationToken);

                var detalle = cuentaEntidad.Name.Trim();
                if (detalle.Length > DetalleMax) detalle = detalle[..DetalleMax];

                lineas.Add(new LineaTransporte
                {
                    CuentaContableCode = cuenta,
                    Detalle = detalle,
                    Cantidad = d.Quantity,
                    PrecioSol = precio,
                    UnidadMedidaCode = unidad,
                    PlantaCode = guia.PlantCode,
                    GuiaNumber = guia.Number,
                    ProductoTipoCode = d.ProductoTipoCode,
                    ProductoCode = d.ProductoCode
                });
            }

            return lineas;
        }

        /// <summary>
        /// Legacy fn_fletes: monto de DFletes por flete, planta y producto (0 si no hay tarifa). Aquí se prefiere
        /// la tarifa del transportista de la guía y, si no existe, la tarifa general (transportista 0000).
        /// </summary>
        public static async Task<decimal> GetTarifaAsync(
            IUnitOfWork uow, string fleteCode, string plantaCode, string productoTipoCode, string productoCode,
            string transportistaCode, CancellationToken cancellationToken)
        {
            var tarifas = await uow.Facturacion.Catalogos.FletesTarifa.Query()
                .AsNoTracking()
                .Where(t => t.FleteCode == fleteCode && t.PlantaCode == plantaCode
                            && t.ProductoTipoCode == productoTipoCode && t.ProductoCode == productoCode
                            && (t.TransportistaCode == transportistaCode || t.TransportistaCode == FleteTarifa.TransportistaGeneral))
                .Select(t => new { t.TransportistaCode, t.Amount })
                .ToListAsync(cancellationToken);

            var propia = tarifas.FirstOrDefault(t => t.TransportistaCode == transportistaCode);
            if (propia is not null) return propia.Amount;

            return tarifas.FirstOrDefault()?.Amount ?? 0m;
        }
    }
}
