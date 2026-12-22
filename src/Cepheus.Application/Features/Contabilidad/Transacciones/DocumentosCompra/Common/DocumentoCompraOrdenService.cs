using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common
{
    public sealed class OrdenPendienteLinea
    {
        /// <summary>Código de artículo (orden de compra) o número de ítem (orden de servicio).</summary>
        public string ItemCode { get; set; } = default!;
        public string Descripcion { get; set; } = default!;
        public string UnidadMedidaCode { get; set; } = default!;
        public decimal Cantidad { get; set; }
        public decimal Entregada { get; set; }
        public decimal Saldo { get; set; }
        /// <summary>Precio unitario en la moneda de la orden.</summary>
        public decimal Precio { get; set; }
        public decimal Descuento { get; set; }
        /// <summary>Precio en soles al tipo de cambio pedido (igual al precio si la orden es en soles).</summary>
        public decimal PrecioSol { get; set; }
    }

    public sealed class OrdenPendienteResponse
    {
        public string Procedencia { get; set; } = default!;
        public string PlantaCode { get; set; } = default!;
        public string Code { get; set; } = default!;
        public string ProveedorCode { get; set; } = default!;
        public string? ProveedorName { get; set; }
        public string MonedaCode { get; set; } = default!;
        public string FormaPagoCode { get; set; } = default!;
        /// <summary>Importe de servicio de la orden de servicio, en la moneda de la orden (0 en orden de compra).</summary>
        public decimal Servicio { get; set; }
        /// <summary>Tipo de cambio venta usado para PrecioSol (1 en soles; null si no hay tipo de cambio para la fecha).</summary>
        public decimal? TipoCambioVenta { get; set; }
        public List<OrdenPendienteLinea> Lineas { get; set; } = new();
    }

    /// <summary>
    /// Vínculo del documento con la orden de compra / orden de servicio (legacy w_com_reg_documentos: codigo_com,
    /// ue_grabardetalle y anulación).
    ///
    ///   Orden de compra: solo activo fijo, planta indicada, estado Aprobado o Entrega parcial.
    ///   Orden de servicio: solo planta OF, estado Aprobado, Entrega parcial o Procesado.
    ///   Cada línea del documento: cantidad &lt;= saldo de la línea y precio &lt;= precio de la orden.
    ///   Al grabar suma la cantidad entregada; la orden queda Cerrada (todo entregado) o en Entrega parcial.
    ///   Al eliminar el documento devuelve las cantidades; la orden vuelve a Aprobado (sin entregas) o Entrega parcial.
    /// </summary>
    public static class DocumentoCompraOrdenService
    {
        public const string PlantaOrdenServicio = "OF";
        public const string TipoCompraActivoFijo = "A";

        public static async Task<OrdenPendienteResponse> GetPendienteAsync(
            IUnitOfWork uow, ProcedenciaDocumentoCompra procedencia, string plantaCode, string code,
            DateOnly? fechaTipoCambio, CancellationToken ct)
        {
            var planta = plantaCode.Trim().ToUpperInvariant();
            var codigo = code.Trim().ToUpperInvariant().PadLeft(6, '0');

            async Task<OrdenPendienteResponse> Completar(OrdenPendienteResponse r)
            {
                r.TipoCambioVenta = await DocumentoCompraTipoCambioResolver.GetVentaAsync(uow, r.MonedaCode, fechaTipoCambio, ct);
                foreach (var l in r.Lineas)
                {
                    l.PrecioSol = r.TipoCambioVenta is > 0
                        ? Math.Round(l.Precio * r.TipoCambioVenta.Value, 5, MidpointRounding.AwayFromZero)
                        : l.Precio;
                }
                return r;
            }

            if (procedencia == ProcedenciaDocumentoCompra.OrdenServicio)
            {
                if (planta != PlantaOrdenServicio)
                {
                    throw new InvalidOperationException("Orden de Servicio no es almacén Oficina.");
                }

                var os = await uow.Logistica.Transacciones.OrdenesServicio.Query()
                    .AsNoTracking()
                    .Include(o => o.Proveedor)
                    .Include(o => o.Detalles).ThenInclude(d => d.Articulo)
                    .FirstOrDefaultAsync(o => o.PlantaCode == planta && o.Code == codigo, ct)
                    ?? throw new KeyNotFoundException("Orden de Servicio no registrada.");

                EnsureEstadoServicio(os.Estado);

                return await Completar(new OrdenPendienteResponse
                {
                    Procedencia = procedencia.ToString(),
                    PlantaCode = os.PlantaCode,
                    Code = os.Code,
                    ProveedorCode = os.ProveedorCode,
                    ProveedorName = os.Proveedor?.LegalName,
                    MonedaCode = os.MonedaCode,
                    FormaPagoCode = os.FormaPagoCode,
                    Servicio = os.Servicio,
                    Lineas = os.Detalles.OrderBy(d => d.ItemNumber)
                        .Select(d => new OrdenPendienteLinea
                        {
                            ItemCode = d.ItemNumber.ToString(),
                            Descripcion = string.IsNullOrWhiteSpace(d.Glosa) ? d.Articulo?.Name ?? string.Empty : d.Glosa!,
                            UnidadMedidaCode = d.Articulo?.UnidadMedidaCode ?? string.Empty,
                            Cantidad = d.Cantidad,
                            Entregada = d.CantidadEntregada,
                            Saldo = d.Cantidad - d.CantidadEntregada,
                            Precio = d.Precio,
                            Descuento = d.Descuento
                        })
                        .Where(l => l.Saldo > 0)
                        .ToList()
                });
            }

            if (procedencia != ProcedenciaDocumentoCompra.OrdenCompra)
            {
                throw new InvalidOperationException("La procedencia indicada no admite orden.");
            }

            var oc = await uow.Logistica.Transacciones.OrdenesCompra.Query()
                .AsNoTracking()
                .Include(o => o.Proveedor)
                .Include(o => o.Detalles).ThenInclude(d => d.Articulo)
                .FirstOrDefaultAsync(o => o.PlantaCode == planta && o.Code == codigo, ct)
                ?? throw new KeyNotFoundException("Orden de Compra no registrada.");

            EnsureEstadoCompra(oc.Estado);
            if (oc.TipoCompraCode != TipoCompraActivoFijo)
            {
                throw new InvalidOperationException("La Orden de Compra no es Activo Fijo.");
            }

            return await Completar(new OrdenPendienteResponse
            {
                Procedencia = procedencia.ToString(),
                PlantaCode = oc.PlantaCode,
                Code = oc.Code,
                ProveedorCode = oc.ProveedorCode,
                ProveedorName = oc.Proveedor?.LegalName,
                MonedaCode = oc.MonedaCode,
                FormaPagoCode = oc.FormaPagoCode,
                Servicio = 0,
                Lineas = oc.Detalles.OrderBy(d => d.ItemNumber)
                    .Select(d => new OrdenPendienteLinea
                    {
                        ItemCode = d.ArticuloCode,
                        Descripcion = d.Articulo?.Name ?? string.Empty,
                        UnidadMedidaCode = d.Articulo?.UnidadMedidaCode ?? string.Empty,
                        Cantidad = d.CantidadArticulo,
                        Entregada = d.CantidadEntregada,
                        Saldo = d.CantidadArticulo - d.CantidadEntregada,
                        Precio = d.PrecioArticulo,
                        Descuento = d.DescuentoArticulo
                    })
                    .Where(l => l.Saldo > 0)
                    .ToList()
            });
        }

        /// <summary>
        /// Al crear el documento: valida cabecera contra la orden, suma lo entregado por cada línea y actualiza el estado.
        /// Devuelve el importe de servicio de la orden de servicio en soles (0 en otro caso).
        /// </summary>
        public static async Task<decimal> AplicarAsync(
            IUnitOfWork uow, DocumentoCompra doc, decimal? tipoCambioVenta, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(doc.OrdenCode))
            {
                return 0;
            }

            var planta = doc.PlantaCode!;
            var codigo = doc.OrdenCode!;
            var lineas = doc.Detalles.Where(d => !string.IsNullOrWhiteSpace(d.OrdenItemCode)).ToList();
            if (lineas.Count == 0)
            {
                throw new InvalidOperationException("El documento ligado a una orden debe tener líneas de la orden.");
            }

            decimal ToSoles(string monedaOrden, decimal importe)
            {
                if (string.Equals(monedaOrden, DocumentoCompraRules.MonedaSoles, StringComparison.OrdinalIgnoreCase))
                {
                    return importe;
                }

                if (tipoCambioVenta is not > 0)
                {
                    throw new InvalidOperationException("No existe tipo de cambio para comparar con el precio de la orden.");
                }

                return importe * tipoCambioVenta.Value;
            }

            if (doc.Procedencia == ProcedenciaDocumentoCompra.OrdenServicio)
            {
                var os = await uow.Logistica.Transacciones.OrdenesServicio.Query()
                    .Include(o => o.Detalles)
                    .FirstOrDefaultAsync(o => o.PlantaCode == planta && o.Code == codigo, ct)
                    ?? throw new KeyNotFoundException("Orden de Servicio no registrada.");

                EnsureEstadoServicio(os.Estado);
                EnsureCabecera(doc, os.ProveedorCode, os.MonedaCode);

                foreach (var l in lineas)
                {
                    var item = os.Detalles.FirstOrDefault(d => d.ItemNumber.ToString() == l.OrdenItemCode)
                        ?? throw new InvalidOperationException($"La línea {l.OrdenItemCode} no existe en la orden de servicio.");
                    EnsureLinea(l, item.Cantidad - item.CantidadEntregada, ToSoles(os.MonedaCode, item.Precio));
                    item.CantidadEntregada += l.Cantidad;
                }

                os.Estado = os.Detalles.All(d => d.CantidadEntregada >= d.Cantidad)
                    ? EstadoOrdenServicio.Cerrado
                    : EstadoOrdenServicio.EntregaParcial;

                return Math.Round(ToSoles(os.MonedaCode, os.Servicio), 2, MidpointRounding.AwayFromZero);
            }

            var oc = await uow.Logistica.Transacciones.OrdenesCompra.Query()
                .Include(o => o.Detalles)
                .FirstOrDefaultAsync(o => o.PlantaCode == planta && o.Code == codigo, ct)
                ?? throw new KeyNotFoundException("Orden de Compra no registrada.");

            EnsureEstadoCompra(oc.Estado);
            if (oc.TipoCompraCode != TipoCompraActivoFijo)
            {
                throw new InvalidOperationException("La Orden de Compra no es Activo Fijo.");
            }

            EnsureCabecera(doc, oc.ProveedorCode, oc.MonedaCode);

            foreach (var l in lineas)
            {
                var item = oc.Detalles.FirstOrDefault(d => d.ArticuloCode == l.OrdenItemCode)
                    ?? throw new InvalidOperationException($"El artículo {l.OrdenItemCode} no existe en la orden de compra.");
                EnsureLinea(l, item.CantidadArticulo - item.CantidadEntregada, ToSoles(oc.MonedaCode, item.PrecioArticulo));
                item.CantidadEntregada += l.Cantidad;
            }

            oc.Estado = oc.Detalles.All(d => d.CantidadEntregada >= d.CantidadArticulo)
                ? EstadoOrdenCompra.Cerrado
                : EstadoOrdenCompra.EntregaParcial;

            return 0;
        }

        /// <summary>Al eliminar el documento: devuelve las cantidades entregadas y reabre la orden.</summary>
        public static async Task RevertirAsync(IUnitOfWork uow, DocumentoCompra doc, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(doc.OrdenCode) || string.IsNullOrWhiteSpace(doc.PlantaCode))
            {
                return;
            }

            var planta = doc.PlantaCode!;
            var codigo = doc.OrdenCode!;
            var lineas = doc.Detalles.Where(d => !string.IsNullOrWhiteSpace(d.OrdenItemCode)).ToList();

            if (doc.Procedencia == ProcedenciaDocumentoCompra.OrdenServicio)
            {
                var os = await uow.Logistica.Transacciones.OrdenesServicio.Query()
                    .Include(o => o.Detalles)
                    .FirstOrDefaultAsync(o => o.PlantaCode == planta && o.Code == codigo, ct);
                if (os is null) return;

                foreach (var l in lineas)
                {
                    var item = os.Detalles.FirstOrDefault(d => d.ItemNumber.ToString() == l.OrdenItemCode);
                    if (item is not null) item.CantidadEntregada = Math.Max(0, item.CantidadEntregada - l.Cantidad);
                }

                os.Estado = os.Detalles.Any(d => d.CantidadEntregada > 0)
                    ? EstadoOrdenServicio.EntregaParcial
                    : EstadoOrdenServicio.Aprobado;
                return;
            }

            if (doc.Procedencia == ProcedenciaDocumentoCompra.OrdenCompra)
            {
                var oc = await uow.Logistica.Transacciones.OrdenesCompra.Query()
                    .Include(o => o.Detalles)
                    .FirstOrDefaultAsync(o => o.PlantaCode == planta && o.Code == codigo, ct);
                if (oc is null) return;

                foreach (var l in lineas)
                {
                    var item = oc.Detalles.FirstOrDefault(d => d.ArticuloCode == l.OrdenItemCode);
                    if (item is not null) item.CantidadEntregada = Math.Max(0, item.CantidadEntregada - l.Cantidad);
                }

                oc.Estado = oc.Detalles.Any(d => d.CantidadEntregada > 0)
                    ? EstadoOrdenCompra.EntregaParcial
                    : EstadoOrdenCompra.Aprobado;
            }
        }

        private static void EnsureEstadoCompra(EstadoOrdenCompra estado)
        {
            if (estado == EstadoOrdenCompra.Cerrado) throw new InvalidOperationException("Orden de Compra ya está recibida.");
            if (estado == EstadoOrdenCompra.Anulado) throw new InvalidOperationException("Orden de Compra ya está anulada.");
            if (estado == EstadoOrdenCompra.Pendiente) throw new InvalidOperationException("Orden de Compra está pendiente de aprobación.");
        }

        private static void EnsureEstadoServicio(EstadoOrdenServicio estado)
        {
            if (estado == EstadoOrdenServicio.Cerrado) throw new InvalidOperationException("Orden de Servicio ya está recibida.");
            if (estado == EstadoOrdenServicio.Anulado) throw new InvalidOperationException("Orden de Servicio ya está anulada.");
            if (estado == EstadoOrdenServicio.Pendiente) throw new InvalidOperationException("Orden de Servicio está pendiente de aprobación.");
        }

        private static void EnsureCabecera(DocumentoCompra doc, string proveedorOrden, string monedaOrden)
        {
            if (!string.Equals(doc.ProveedorCode, proveedorOrden, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("El proveedor del documento no coincide con el de la orden.");
            }

            if (!string.Equals(doc.MonedaCode, monedaOrden, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("La moneda del documento no coincide con la de la orden.");
            }
        }

        private static void EnsureLinea(DocumentoCompraDetalle linea, decimal saldo, decimal precioOrdenSol)
        {
            if (linea.Cantidad > saldo)
            {
                throw new InvalidOperationException(
                    $"Cantidad no puede ser mayor a la Orden de Compra (línea {linea.OrdenItemCode}: saldo {saldo:0.####}).");
            }

            if (linea.PrecioSol > precioOrdenSol + 0.00001m)
            {
                throw new InvalidOperationException(
                    $"Precio Actual no puede ser mayor a precio de la Orden de Compra (línea {linea.OrdenItemCode}).");
            }
        }
    }
}
