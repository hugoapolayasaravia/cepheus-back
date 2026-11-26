using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.Pedidos.PendientesCompra;

public sealed class GetPedidosPendientesCompraQueryHandler
    : IRequestHandler<GetPedidosPendientesCompraQuery, List<PedidoPendienteCompraResponse>>
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _current;

    public GetPedidosPendientesCompraQueryHandler(IUnitOfWork uow, ICurrentUserService current)
    {
        _uow = uow;
        _current = current;
    }

    public async Task<List<PedidoPendienteCompraResponse>> Handle(GetPedidosPendientesCompraQuery r, CancellationToken ct)
    {
        var planta = r.PlantaCode.Trim().ToUpperInvariant();

        var uid = _current.UserId ?? -1;
        var inscrito = await _uow.Logistica.Catalogos.UsuariosPlanta.Query()
            .AnyAsync(x => x.UserId == uid && x.PlantaCode == planta, ct);
        if (!inscrito) throw new UnauthorizedAccessException($"No está inscrito en la planta {planta}.");

        var pedidos = _uow.Logistica.Transacciones.Pedidos.Query().AsNoTracking()
            .Where(p => p.PlantaCode == planta
                        && (p.EstadoPedido == EstadoPedido.Aprobado || p.EstadoPedido == EstadoPedido.CompraParcial));

        if (r.FechaEntregaDesde.HasValue) { var d = r.FechaEntregaDesde.Value.Date; pedidos = pedidos.Where(p => p.FechaEntrega >= d); }
        if (r.FechaEntregaHasta.HasValue) { var h = r.FechaEntregaHasta.Value.Date.AddDays(1); pedidos = pedidos.Where(p => p.FechaEntrega < h); }

        var lineas =
            from p in pedidos
            from d in p.Detalles
            where (d.EstadoPedidoDetalle == EstadoPedidoDetalle.Pendiente || d.EstadoPedidoDetalle == EstadoPedidoDetalle.CompraParcial)
                  && d.CantidadArticulo - d.CantidadEnCompra > 0
            join scc in _uow.Logistica.Maestros.SubCentrosCosto.Query() on p.SubCentroCostoCode equals scc.Code
            join art in _uow.Logistica.Maestros.Articulos.Query() on d.ArticuloCode equals art.Code into ga
            from art in ga.DefaultIfEmpty()
            join prv in _uow.Logistica.Maestros.Proveedores.Query() on d.ProveedorCode equals prv.Code into gp
            from prv in gp.DefaultIfEmpty()
            join st in _uow.Logistica.Maestros.StockArticulos.Query()
                on new { P = d.PlantaCode, A = d.ArticuloCode } equals new { P = st.PlantaCode, A = (string?)st.ArticuloCode } into gs
            from st in gs.DefaultIfEmpty()
            select new PedidoPendienteCompraResponse
            {
                PlantaCode = d.PlantaCode,
                PedidoCode = d.PedidoCode,
                ItemNumber = d.ItemNumber,
                FechaEntrega = p.FechaEntrega,
                Observaciones = p.Observaciones,
                OrdenTrabajoCode = p.OrdenTrabajoCode,
                TipoValeCode = p.TipoValeCode,
                FamiliaCode = art != null ? art.SubFamilia.FamiliaCode : "ZZ",
                FamiliaNombre = art != null ? art.SubFamilia.Familia.Name : "NO ASIGNADO",
                SubFamiliaCode = art != null ? art.SubFamiliaCode : "ZZZZ",
                SubFamiliaNombre = art != null ? art.SubFamilia.Name : "NO ASIGNADO",
                ArticuloCode = d.ArticuloCode,
                DescripcionArticulo = d.DescripcionArticulo,
                UnidadMedidaCode = d.UnidadMedidaCode,
                ProveedorCode = d.ProveedorCode,
                ProveedorNombre = prv != null ? prv.LegalName : null,
                CantidadPedida = d.CantidadArticulo,
                Saldo = d.CantidadArticulo - d.CantidadEnCompra,
                PrecioPedido = d.PrecioArticulo,
                // Legacy: costo del stock si existe y es > 0; si no, el precio del pedido (USD = precio / 2.8).
                CostoUnitario = st != null && st.UnitCost > 0 ? st.UnitCost : d.PrecioArticulo,
                CostoUnitarioUsd = st != null && st.UnitCostUsd > 0 ? st.UnitCostUsd : d.PrecioArticulo / 2.8m,
                Stock = st != null ? st.Quantity : 0,
                CentroCostoCode = scc.CentroCostoCode ?? "",
                CentroCostoNombre = scc.CentroCosto != null ? scc.CentroCosto!.Name : "",
                SubCentroCostoCode = scc.Code,
                SubCentroCostoNombre = scc.Name,
            };

        if (!string.IsNullOrWhiteSpace(r.FamiliaCode)) { var v = r.FamiliaCode.Trim().ToUpperInvariant(); lineas = lineas.Where(x => x.FamiliaCode == v); }
        if (!string.IsNullOrWhiteSpace(r.SubFamiliaCode)) { var v = r.SubFamiliaCode.Trim().ToUpperInvariant(); lineas = lineas.Where(x => x.SubFamiliaCode == v); }
        if (!string.IsNullOrWhiteSpace(r.ProveedorCode)) { var v = r.ProveedorCode.Trim().ToUpperInvariant(); lineas = lineas.Where(x => x.ProveedorCode == v); }
        if (!string.IsNullOrWhiteSpace(r.CentroCostoCode)) { var v = r.CentroCostoCode.Trim().ToUpperInvariant(); lineas = lineas.Where(x => x.CentroCostoCode == v); }
        if (!string.IsNullOrWhiteSpace(r.SubCentroCostoCode)) { var v = r.SubCentroCostoCode.Trim().ToUpperInvariant(); lineas = lineas.Where(x => x.SubCentroCostoCode == v); }

        return await lineas
            .OrderBy(x => x.FamiliaCode).ThenBy(x => x.SubFamiliaCode)
            .ThenBy(x => x.CentroCostoCode).ThenBy(x => x.SubCentroCostoCode).ThenBy(x => x.ArticuloCode)
            .ToListAsync(ct);
    }
}
