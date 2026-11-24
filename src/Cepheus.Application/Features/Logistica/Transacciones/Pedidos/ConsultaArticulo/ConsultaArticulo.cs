// Cepheus.Application/Features/Logistica/Transacciones/Pedidos/ConsultaArticulo/ConsultaArticulo.cs
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.ConsultaArticulo;

/// <summary>
/// Consultas del menú contextual de «Generar compra por requisición» (legacy w_solicitud_articulos, clic derecho):
/// «Consumos de Artículos» (Logi_sp_Listado_Consumo_Articulos) y «Compras de Artículos» (Logi_sp_Listado_Compras_Articulos).
/// </summary>
public sealed record GetConsumosArticuloQuery(string PlantaCode, string ArticuloCode, DateTime? Hasta)
    : IRequest<List<ConsumoArticuloResponse>>;

public sealed record GetComprasArticuloQuery(string PlantaCode, string ArticuloCode)
    : IRequest<List<CompraArticuloResponse>>;

public sealed class ConsumoArticuloResponse
{
    /// <summary>Año y mes (AAAAMM).</summary>
    public string Periodo { get; set; } = default!;
    public string ArticuloCode { get; set; } = default!;
    public string ArticuloNombre { get; set; } = default!;
    public string UnidadMedidaCode { get; set; } = default!;
    public decimal Cantidad { get; set; }
    public decimal Stock { get; set; }
    public decimal CostoSoles { get; set; }
    public decimal CostoDolares { get; set; }
    public decimal PrecioPromedio { get; set; }
}

public sealed class CompraArticuloResponse
{
    public DateTime Fecha { get; set; }
    public string ProveedorCode { get; set; } = default!;
    public string? ProveedorNombre { get; set; }
    public string MonedaCode { get; set; } = default!;
    public string ArticuloCode { get; set; } = default!;
    public string ArticuloNombre { get; set; } = default!;
    public string UnidadMedidaCode { get; set; } = default!;
    public decimal Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public decimal Stock { get; set; }
    public decimal CostoSoles { get; set; }
    public decimal CostoDolares { get; set; }
    public decimal PrecioPromedio { get; set; }
}

public sealed class GetConsumosArticuloQueryHandler : IRequestHandler<GetConsumosArticuloQuery, List<ConsumoArticuloResponse>>
{
    private readonly IUnitOfWork _uow;
    public GetConsumosArticuloQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<ConsumoArticuloResponse>> Handle(GetConsumosArticuloQuery r, CancellationToken ct)
    {
        var planta = r.PlantaCode.Trim().ToUpperInvariant();
        var art = r.ArticuloCode.Trim().ToUpperInvariant();

        // Legacy: desde el mismo mes del año anterior hasta el mes anterior al de la fecha final del filtro.
        var h = (r.Hasta ?? DateTime.Today).Date;
        var fin = new DateTime(h.Year, h.Month, 1);
        var desde = fin.AddYears(-1);
        var hastaExcl = fin; // el mes de la fecha final no entra (legacy: mes anterior)

        var articulo = await _uow.Logistica.Maestros.Articulos.Query().AsNoTracking()
            .FirstOrDefaultAsync(a => a.Code == art, ct);
        if (articulo is null) return new List<ConsumoArticuloResponse>();

        var stock = await _uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
            .FirstOrDefaultAsync(s => s.PlantaCode == planta && s.ArticuloCode == art, ct);

        var filas = await _uow.Logistica.Transacciones.ValeDetalles.Query().AsNoTracking()
            .Where(d => d.PlantaCode == planta && d.ArticuloCode == art
                        && d.Estado == EstadoValeDetalle.Procesado
                        && d.Vale.FechaEntrega >= desde && d.Vale.FechaEntrega < hastaExcl)
            .GroupBy(d => new { d.Vale.FechaEntrega.Year, d.Vale.FechaEntrega.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Cantidad = g.Sum(x => x.Cantidad) })
            .ToListAsync(ct);

        return filas
            .OrderByDescending(f => f.Year).ThenByDescending(f => f.Month)
            .Select(f => new ConsumoArticuloResponse
            {
                Periodo = $"{f.Year:0000}{f.Month:00}",
                ArticuloCode = art,
                ArticuloNombre = articulo.Name,
                UnidadMedidaCode = articulo.UnidadMedidaCode,
                Cantidad = f.Cantidad,
                Stock = stock?.Quantity ?? 0m,
                CostoSoles = stock?.UnitCost ?? 0m,
                CostoDolares = stock?.UnitCostUsd ?? 0m,
                PrecioPromedio = Math.Round(stock?.AverageCost ?? 0m, 4)
            })
            .ToList();
    }
}

public sealed class GetComprasArticuloQueryHandler : IRequestHandler<GetComprasArticuloQuery, List<CompraArticuloResponse>>
{
    private readonly IUnitOfWork _uow;
    public GetComprasArticuloQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CompraArticuloResponse>> Handle(GetComprasArticuloQuery r, CancellationToken ct)
    {
        var planta = r.PlantaCode.Trim().ToUpperInvariant();
        var art = r.ArticuloCode.Trim().ToUpperInvariant();

        var articulo = await _uow.Logistica.Maestros.Articulos.Query().AsNoTracking()
            .FirstOrDefaultAsync(a => a.Code == art, ct);
        if (articulo is null) return new List<CompraArticuloResponse>();

        var stock = await _uow.Logistica.Maestros.StockArticulos.Query().AsNoTracking()
            .FirstOrDefaultAsync(s => s.PlantaCode == planta && s.ArticuloCode == art, ct);

        var filas = await (
            from d in _uow.Logistica.Transacciones.NotaIngresoDetalles.Query().AsNoTracking()
            where d.PlantaCode == planta && d.ArticuloCode == art
            join prv in _uow.Logistica.Maestros.Proveedores.Query().AsNoTracking()
                on d.NotaIngreso.ProveedorCode equals prv.Code into gp
            from prv in gp.DefaultIfEmpty()
            orderby d.NotaIngreso.FechaRecepcion descending
            select new CompraArticuloResponse
            {
                Fecha = d.NotaIngreso.FechaRecepcion,
                ProveedorCode = d.NotaIngreso.ProveedorCode,
                ProveedorNombre = prv != null ? prv.LegalName : null,
                MonedaCode = d.NotaIngreso.MonedaCode,
                ArticuloCode = art,
                Cantidad = d.Cantidad,
                Precio = d.Precio,
                Descuento = d.Descuento,
                Total = d.Total
            }).ToListAsync(ct);

        foreach (var f in filas)
        {
            f.ArticuloNombre = articulo.Name;
            f.UnidadMedidaCode = articulo.UnidadMedidaCode;
            f.Stock = stock?.Quantity ?? 0m;
            f.CostoSoles = stock?.UnitCost ?? 0m;
            f.CostoDolares = stock?.UnitCostUsd ?? 0m;
            f.PrecioPromedio = Math.Round(stock?.AverageCost ?? 0m, 4);
        }
        return filas;
    }
}
