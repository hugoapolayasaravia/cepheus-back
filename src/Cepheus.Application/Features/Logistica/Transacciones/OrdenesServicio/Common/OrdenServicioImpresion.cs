using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common
{
    public record OrdenServicioImpresionLinea(
        int Item, string ArticuloCode, string Descripcion, string Unidad, decimal Cantidad, decimal Precio, decimal Descuento, decimal Total,
        string TipoOs, string? OrdenTrabajo, string SubCentroCosto, string? Glosa);

    /// <summary>Datos de la orden de servicio ya resueltos (códigos con su nombre) para armar el PDF.</summary>
    public class OrdenServicioImpresion
    {
        public string Code { get; set; } = default!;
        public string Planta { get; set; } = default!;
        public string Estado { get; set; } = default!;
        public DateTime FechaProceso { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public string ProveedorCode { get; set; } = default!;
        public string ProveedorNombre { get; set; } = default!;
        public string? ProveedorDocumento { get; set; }
        public string TipoDocumento { get; set; } = default!;
        public string? NumeroDocumento { get; set; }
        public string FormaPago { get; set; } = default!;
        public string MonedaCode { get; set; } = default!;
        public string Comprador { get; set; } = default!;
        public string LugarEnvio { get; set; } = default!;
        public string Tramite { get; set; } = default!;
        public string UnidadNegocio { get; set; } = default!;
        public string? Nota { get; set; }
        public string? Observaciones1 { get; set; }
        public string? Observaciones2 { get; set; }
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
        public List<OrdenServicioImpresionLinea> Lineas { get; set; } = new();
    }

    public static class OrdenServicioImpresionReader
    {
        private static string Cn(string code, string? name) => string.IsNullOrWhiteSpace(name) ? code : $"{code} · {name}";

        public static async Task<OrdenServicioImpresion> GetAsync(IUnitOfWork uow, string plantaCode, string code, CancellationToken ct)
        {
            plantaCode = plantaCode.Trim().ToUpperInvariant();
            code = code.Trim().ToUpperInvariant();

            var o = await uow.Logistica.Transacciones.OrdenesServicio.Query()
                .AsNoTracking()
                .Include(x => x.Planta)
                .Include(x => x.ComprobantePago)
                .Include(x => x.Proveedor)
                .Include(x => x.FormaPago)
                .Include(x => x.Comprador)
                .Include(x => x.LugarEnvio)
                .Include(x => x.Tramite)
                .Include(x => x.NotaCompra)
                .Include(x => x.UnidadNegocio)
                .Include(x => x.Detalles).ThenInclude(d => d.Articulo)
                .Include(x => x.Detalles).ThenInclude(d => d.TipoVale)
                .Include(x => x.Detalles).ThenInclude(d => d.SubCentroCosto)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.PlantaCode == plantaCode && x.Code == code, ct);

            if (o is null)
            {
                throw new KeyNotFoundException($"La Orden de Servicio {plantaCode}/{code} no existe.");
            }

            return new OrdenServicioImpresion
            {
                Code = o.Code,
                Planta = Cn(o.PlantaCode, o.Planta?.Name),
                Estado = o.Estado.ToString(),
                FechaProceso = o.CreatedAt,
                FechaEmision = o.FechaEmision,
                FechaRecepcion = o.FechaRecepcion,
                ProveedorCode = o.ProveedorCode,
                ProveedorNombre = o.Proveedor?.LegalName ?? o.ProveedorCode,
                ProveedorDocumento = o.Proveedor?.DocumentNumber,
                TipoDocumento = Cn(o.ComprobantePagoCode, o.ComprobantePago?.Name),
                NumeroDocumento = o.NumeroDocumento,
                FormaPago = Cn(o.FormaPagoCode, o.FormaPago?.Name),
                MonedaCode = o.MonedaCode,
                Comprador = Cn(o.CompradorCode, o.Comprador?.Name),
                LugarEnvio = Cn(o.LugarEnvioCode, o.LugarEnvio?.Name),
                Tramite = Cn(o.TramiteCode, o.Tramite?.Name),
                UnidadNegocio = Cn(o.UnidadNegocioCode, o.UnidadNegocio?.Name),
                Nota = o.NotaCompraCode is null ? null : Cn(o.NotaCompraCode, o.NotaCompra?.Name),
                Observaciones1 = o.Observaciones1,
                Observaciones2 = o.Observaciones2,
                CreadoPor = o.CreatedBy,
                AprobadoPor = o.AprobadoPor,
                FechaAprobacion = o.FechaAprobacion,
                Neto = o.Total,
                Igv = o.Igv,
                NoGravable = o.NoGravable,
                Renta = o.Renta,
                Fonavi = o.Fonavi,
                Servicio = o.Servicio,
                IgvExterior = o.IgvExterior,
                Total = o.Monto,
                Lineas = o.Detalles.OrderBy(d => d.ItemNumber)
                    .Select(d => new OrdenServicioImpresionLinea(
                        d.ItemNumber, d.ArticuloCode, d.Articulo?.Name ?? string.Empty, d.Articulo?.UnidadMedidaCode ?? string.Empty,
                        d.Cantidad, d.Precio, d.Descuento, d.Total,
                        d.TipoVale?.Name ?? d.TipoValeCode, d.OrdenTrabajoCode, Cn(d.SubCentroCostoCode, d.SubCentroCosto?.Name), d.Glosa))
                    .ToList(),
            };
        }
    }
}
