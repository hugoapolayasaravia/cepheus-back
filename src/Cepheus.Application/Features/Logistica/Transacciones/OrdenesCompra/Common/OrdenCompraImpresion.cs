using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Enum;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompra.Common
{
    public record OrdenCompraImpresionLinea(int Item, string ArticuloCode, string Descripcion, string Unidad, decimal Cantidad, decimal Precio, decimal Descuento, decimal Total);

    /// <summary>Datos de la orden de compra ya resueltos (códigos con su nombre) para armar el PDF.</summary>
    public class OrdenCompraImpresion
    {
        public string Code { get; set; } = default!;
        public string Planta { get; set; } = default!;
        public string Estado { get; set; } = default!;
        public DateTime FechaProceso { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string ProveedorCode { get; set; } = default!;
        public string ProveedorNombre { get; set; } = default!;
        public string? ProveedorDocumento { get; set; }
        public string TipoOrden { get; set; } = default!;
        public string TipoDocumento { get; set; } = default!;
        public string FormaPago { get; set; } = default!;
        public string MonedaCode { get; set; } = default!;
        public string Comprador { get; set; } = default!;
        public string LugarEnvio { get; set; } = default!;
        public string Tramite { get; set; } = default!;
        public string UnidadNegocio { get; set; } = default!;
        public string? Nota { get; set; }
        public string? Observaciones1 { get; set; }
        public string? Observaciones2 { get; set; }
        public string? MotivoAnulacion { get; set; }
        public string? CreadoPor { get; set; }
        public string? AprobadoPor { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public decimal Neto { get; set; }
        public decimal Igv { get; set; }
        public decimal NoGravable { get; set; }
        public decimal Renta { get; set; }
        public decimal Fonavi { get; set; }
        public decimal Servicio { get; set; }
        public decimal IgvExterior { get; set; }
        public decimal Total { get; set; }
        public List<OrdenCompraImpresionLinea> Lineas { get; set; } = new();
    }

    public static class OrdenCompraImpresionReader
    {
        private static string Cn(string code, string? name) => string.IsNullOrWhiteSpace(name) ? code : $"{code} · {name}";

        public static async Task<OrdenCompraImpresion> GetAsync(IUnitOfWork uow, string plantaCode, string code, CancellationToken ct)
        {
            plantaCode = plantaCode.Trim().ToUpperInvariant();
            code = code.Trim().ToUpperInvariant();

            var o = await uow.Logistica.Transacciones.OrdenesCompra.Query()
                .AsNoTracking()
                .Include(x => x.Planta)
                .Include(x => x.TipoCompra)
                .Include(x => x.ComprobantePago)
                .Include(x => x.Proveedor)
                .Include(x => x.Comprador)
                .Include(x => x.LugarEnvio)
                .Include(x => x.FormaPago)
                .Include(x => x.Tramite)
                .Include(x => x.UnidadNegocio)
                .Include(x => x.NotaCompra)
                .Include(x => x.Detalles).ThenInclude(d => d.Articulo)
                .FirstOrDefaultAsync(x => x.PlantaCode == plantaCode && x.Code == code, ct);

            if (o is null)
            {
                throw new KeyNotFoundException($"Orden de Compra {plantaCode}/{code} no encontrada.");
            }

            return new OrdenCompraImpresion
            {
                Code = o.Code,
                Planta = Cn(o.PlantaCode, o.Planta?.Name),
                Estado = o.Estado.ToString(),
                FechaProceso = o.CreatedAt,
                FechaEntrega = o.FechaEntrega,
                ProveedorCode = o.ProveedorCode,
                ProveedorNombre = o.Proveedor?.LegalName ?? o.ProveedorCode,
                ProveedorDocumento = o.Proveedor?.DocumentNumber,
                TipoOrden = Cn(o.TipoCompraCode, o.TipoCompra?.Name),
                TipoDocumento = Cn(o.ComprobantePagoCode, o.ComprobantePago?.Name),
                FormaPago = Cn(o.FormaPagoCode, o.FormaPago?.Name),
                MonedaCode = o.MonedaCode,
                Comprador = Cn(o.CompradorCode, o.Comprador?.Name),
                LugarEnvio = Cn(o.LugarEnvioCode, o.LugarEnvio?.Name),
                Tramite = Cn(o.TramiteCode, o.Tramite?.Name),
                UnidadNegocio = Cn(o.UnidadNegocioCode, o.UnidadNegocio?.Name),
                Nota = o.NotaCompraCode is null ? null : Cn(o.NotaCompraCode, o.NotaCompra?.Name),
                Observaciones1 = o.Observaciones1,
                Observaciones2 = o.Observaciones2,
                MotivoAnulacion = o.MotivoAnulacion,
                CreadoPor = o.CreatedBy,
                AprobadoPor = o.AprobadoPor,
                FechaAprobacion = o.FechaAprobacion,
                Neto = o.NetoCompra,
                Igv = o.IgvCompra,
                NoGravable = o.NoGravableCompra,
                Renta = o.RentaCompra,
                Fonavi = o.FonaviCompra,
                Servicio = o.ServicioCompra,
                IgvExterior = o.IgvExteriorCompra,
                Total = o.TotalCompra,
                Lineas = o.Detalles.OrderBy(d => d.ItemNumber)
                    .Select(d => new OrdenCompraImpresionLinea(d.ItemNumber, d.ArticuloCode, d.Articulo?.Name ?? string.Empty, d.Articulo?.UnidadMedidaCode ?? string.Empty,
                        d.CantidadArticulo, d.PrecioArticulo, d.DescuentoArticulo, d.TotalArticulo))
                    .ToList(),
            };
        }
    }
}
