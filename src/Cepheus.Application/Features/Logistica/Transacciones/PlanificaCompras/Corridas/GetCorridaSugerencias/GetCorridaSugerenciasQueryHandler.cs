using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetCorridaSugerencias;

public sealed class GetCorridaSugerenciasQueryHandler
    : IRequestHandler<GetCorridaSugerenciasQuery, CorridaSugerenciasResponse>
{
    private readonly IUnitOfWork _uow;

    public GetCorridaSugerenciasQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CorridaSugerenciasResponse> Handle(GetCorridaSugerenciasQuery request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);
        var periodo = request.PeriodCode.Trim();
        var proceso = request.NumeroProceso.Trim();
        var tx = _uow.Logistica.Transacciones;

        var corrida = await tx.PlaniCorridas.Query().AsNoTracking()
            .FirstOrDefaultAsync(c => c.PlantaCode == planta && c.PeriodCode == periodo && c.NumeroProceso == proceso, ct)
            ?? throw new KeyNotFoundException($"La corrida {periodo} / {proceso} de la planta {planta} no existe.");

        var query = tx.PlaniSugerencias.Query().AsNoTracking().Where(s => s.CorridaId == corrida.Id);

        if (request.SoloPendientes)
            query = query.Where(s => s.Estado == EstadoPlaniSugerencia.Pendiente);

        if (request.SoloConSugerencia)
            query = query.Where(s => s.CantidadSugerida > 0);

        if (!string.IsNullOrWhiteSpace(request.ArticuloCode))
        {
            var articulo = request.ArticuloCode.Trim();
            query = query.Where(s => s.ArticuloCode == articulo);
        }

        var filas = await query
            .OrderByDescending(s => s.ValorSugerido).ThenByDescending(s => s.CantidadSugerida)
            .Select(s => new
            {
                s.Id, s.NumeroOrden, s.ArticuloCode,
                ArticuloName = s.Articulo.Name,
                s.Articulo.UnidadMedidaCode,
                s.SubFamiliaCode, s.Metodo, s.Abc, s.ProveedorCode,
                Fabricante = s.Articulo.ManufacturerCode,
                s.StockActual, s.StockTransito, s.StockPrevisto, s.PuntoPedido, s.StockMinimo, s.StockMaximo,
                s.CantidadSugerida, s.PrecioPromedio, s.ValorSugerido,
                s.FechaGeneracion, s.FechaEntregaEstimada, s.Estado, s.Motivo, s.PedidoCode
            })
            .ToListAsync(ct);

        var lineas = filas.Select(s => new SugerenciaLineaResponse(
            s.Id, s.NumeroOrden, s.ArticuloCode, s.ArticuloName, s.UnidadMedidaCode, s.SubFamiliaCode,
            s.Metodo?.ToString(), s.Abc?.ToString(), s.ProveedorCode, s.Fabricante,
            s.StockActual, s.StockTransito, s.StockPrevisto, s.PuntoPedido, s.StockMinimo, s.StockMaximo,
            s.CantidadSugerida, s.PrecioPromedio, s.ValorSugerido,
            s.FechaGeneracion, s.FechaEntregaEstimada, s.Estado.ToString(), s.Motivo, s.PedidoCode)).ToList();

        var resumen = filas
            .GroupBy(s => new { s.Metodo, s.Abc })
            .OrderBy(g => g.Key.Metodo).ThenBy(g => g.Key.Abc)
            .Select(g => new ResumenSugerenciaResponse(
                g.Key.Metodo?.ToString(), g.Key.Abc?.ToString(),
                g.Count(), g.Sum(x => x.CantidadSugerida), g.Sum(x => x.ValorSugerido),
                g.Min(x => x.ValorSugerido), g.Max(x => x.ValorSugerido)))
            .ToList();

        return new CorridaSugerenciasResponse(CorridaMapper.ToResponse(corrida), resumen, lineas);
    }
}
