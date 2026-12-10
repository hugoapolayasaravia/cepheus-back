using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Articulos.UpdateArticuloPlani;

public sealed class UpdateArticuloPlaniCommandHandler : IRequestHandler<UpdateArticuloPlaniCommand, PlaniMensajeResponse>
{
    private readonly IUnitOfWork _uow;

    public UpdateArticuloPlaniCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PlaniMensajeResponse> Handle(UpdateArticuloPlaniCommand request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);
        var codigo = request.ArticuloCode.Trim().ToUpperInvariant();

        var existe = await _uow.Logistica.Maestros.Articulos.Query().AsNoTracking()
            .AnyAsync(a => a.Code == codigo && a.IsActive, ct);
        if (!existe)
            throw new KeyNotFoundException($"El artículo {codigo} no existe o está inactivo.");

        var stock = await _uow.Logistica.Maestros.StockArticulos.Query()
            .FirstOrDefaultAsync(s => s.PlantaCode == planta && s.ArticuloCode == codigo, ct)
            ?? throw new InvalidOperationException(
                $"El artículo {codigo} no tiene stock en la planta {planta}: créelo primero en Maestros / Artículos / Stock.");

        stock.MinStock = request.StockMinimo;
        stock.MaxStock = request.StockMaximo;

        var param = await _uow.Logistica.Transacciones.PlaniArticuloParams.Query()
            .FirstOrDefaultAsync(p => p.PlantaCode == planta && p.ArticuloCode == codigo, ct);

        if (param is null)
        {
            param = new PlaniArticuloParam { PlantaCode = planta, ArticuloCode = codigo, IsActive = true };
            await _uow.Logistica.Transacciones.PlaniArticuloParams.AddAsync(param, ct);
        }

        param.StockMinimo = request.StockMinimo;
        param.StockMaximo = request.StockMaximo;
        param.StockSeguridad = request.StockSeguridad;
        param.LoteCompra = request.LoteCompra;
        param.MultiploCompra = request.MultiploCompra;

        await _uow.SaveChangesAsync(ct);
        return new PlaniMensajeResponse($"Parámetros del artículo {codigo} guardados.");
    }
}
