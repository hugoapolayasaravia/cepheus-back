using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetDetalleCalculo;

public sealed class GetDetalleCalculoQueryHandler : IRequestHandler<GetDetalleCalculoQuery, DetalleCalculoResponse>
{
    private readonly IUnitOfWork _uow;

    public GetDetalleCalculoQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<DetalleCalculoResponse> Handle(GetDetalleCalculoQuery request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);
        var periodo = request.PeriodCode.Trim();
        var proceso = request.NumeroProceso.Trim();
        var articulo = request.ArticuloCode.Trim();

        var fila = await _uow.Logistica.Transacciones.PlaniCalculos.Query().AsNoTracking()
            .Where(c => c.Corrida.PlantaCode == planta
                        && c.Corrida.PeriodCode == periodo
                        && c.Corrida.NumeroProceso == proceso
                        && c.ArticuloCode == articulo)
            .Select(c => new
            {
                c.ArticuloCode, ArticuloName = c.Articulo.Name, c.Metodo, c.Abc,
                c.ConsumoPromedioUsado, c.ConsumoDiario, c.LeadTimeUsado, c.StockSeguridad, c.PuntoPedido,
                c.StockMinimo, c.StockMaximo, c.StockActual, c.StockTransito, c.StockPrevisto,
                c.CantidadSugerida, c.PrecioPromedio, c.ValorSugerido, c.Disparo, c.Motivo
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"El artículo {articulo} no tiene cálculo en la corrida {periodo} / {proceso}.");

        return new DetalleCalculoResponse(
            fila.ArticuloCode, fila.ArticuloName, fila.Metodo?.ToString(), fila.Abc?.ToString(),
            fila.ConsumoPromedioUsado, fila.ConsumoDiario, fila.LeadTimeUsado, fila.StockSeguridad, fila.PuntoPedido,
            fila.StockMinimo, fila.StockMaximo, fila.StockActual, fila.StockTransito, fila.StockPrevisto,
            fila.CantidadSugerida, fila.PrecioPromedio, fila.ValorSugerido, fila.Disparo, fila.Motivo);
    }
}
