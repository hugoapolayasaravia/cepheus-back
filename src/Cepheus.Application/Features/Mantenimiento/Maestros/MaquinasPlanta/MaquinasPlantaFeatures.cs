using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.Vales.ValeMaquinas;
using Cepheus.Domain.Mantenimiento.Maestros;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Mantenimiento.Maestros.MaquinasPlanta;

/// <summary>Stock de máquinas/herramientas de un almacén (legacy TMaquinasPlantas).</summary>
public sealed record ListMaquinasPlantaQuery(string PlantaCode) : IRequest<List<MaquinaStockResponse>>;

public sealed record SetMaquinaPlantaStockCommand(string PlantaCode, string MaquinaCode, decimal Cantidad)
    : IRequest<MaquinaStockResponse>;

public sealed record SetMaquinaPlantaStockRequest(decimal Cantidad);

/// <summary>Stock de UNA máquina en cada almacén (pestaña "Stocks - Almacén" del maestro de máquinas, legacy w_maquinas).</summary>
public sealed record ListStockPorMaquinaQuery(string MaquinaCode) : IRequest<List<StockMaquinaAlmacenResponse>>;

public sealed class StockMaquinaAlmacenResponse
{
    public string PlantaCode { get; set; } = default!;
    public string PlantaName { get; set; } = default!;
    public decimal Stock { get; set; }
    public decimal Reservado { get; set; }
    public decimal Disponible { get; set; }
}

public sealed class MaquinasPlantaHandlers :
    IRequestHandler<ListMaquinasPlantaQuery, List<MaquinaStockResponse>>,
    IRequestHandler<SetMaquinaPlantaStockCommand, MaquinaStockResponse>,
    IRequestHandler<ListStockPorMaquinaQuery, List<StockMaquinaAlmacenResponse>>
{
    private readonly IUnitOfWork _uow;
    public MaquinasPlantaHandlers(IUnitOfWork uow) => _uow = uow;

    public async Task<List<MaquinaStockResponse>> Handle(ListMaquinasPlantaQuery r, CancellationToken ct)
    {
        var planta = r.PlantaCode.Trim().ToUpperInvariant();

        var maquinas = await _uow.Mantenimiento.Catalogos.Maquinas.Query().AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.Name).Select(x => new { x.Code, x.Name }).ToListAsync(ct);

        var stocks = await _uow.Mantenimiento.Maestros.MaquinasPlanta.Query().AsNoTracking()
            .Where(x => x.PlantaCode == planta).ToDictionaryAsync(x => x.MaquinaCode, x => x.Cantidad, ct);

        var reservas = await _uow.Logistica.Transacciones.ValeMaquinas.Query().AsNoTracking()
            .Where(x => x.PlantaCode == planta
                        && x.Estado == Cepheus.Domain.Logistica.Enum.EstadoValeMaquina.Retirada
                        && x.Vale.Estado != Cepheus.Domain.Logistica.Enum.EstadoVale.Anulado)
            .GroupBy(x => x.MaquinaCode)
            .Select(g => new { Code = g.Key, Total = g.Sum(v => v.Cantidad) })
            .ToDictionaryAsync(x => x.Code, x => x.Total, ct);

        return maquinas.Select(m =>
        {
            var stock = stocks.GetValueOrDefault(m.Code);
            var res = reservas.GetValueOrDefault(m.Code);
            return new MaquinaStockResponse
            {
                PlantaCode = planta, MaquinaCode = m.Code, MaquinaName = m.Name,
                Stock = stock, Reservado = res, Disponible = stock - res
            };
        }).ToList();
    }

    public async Task<List<StockMaquinaAlmacenResponse>> Handle(ListStockPorMaquinaQuery r, CancellationToken ct)
    {
        var maquina = r.MaquinaCode.Trim().ToUpperInvariant();

        var existe = await _uow.Mantenimiento.Catalogos.Maquinas.Query().AnyAsync(x => x.Code == maquina, ct);
        if (!existe) throw new KeyNotFoundException($"La máquina/herramienta {maquina} no existe.");

        var plantas = await _uow.Comunes.Plantas.Query().AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.Code).Select(x => new { x.Code, x.Name }).ToListAsync(ct);

        var stocks = await _uow.Mantenimiento.Maestros.MaquinasPlanta.Query().AsNoTracking()
            .Where(x => x.MaquinaCode == maquina).ToDictionaryAsync(x => x.PlantaCode, x => x.Cantidad, ct);

        var reservas = await _uow.Logistica.Transacciones.ValeMaquinas.Query().AsNoTracking()
            .Where(x => x.MaquinaCode == maquina
                        && x.Estado == Cepheus.Domain.Logistica.Enum.EstadoValeMaquina.Retirada
                        && x.Vale.Estado != Cepheus.Domain.Logistica.Enum.EstadoVale.Anulado)
            .GroupBy(x => x.PlantaCode)
            .Select(g => new { Code = g.Key, Total = g.Sum(v => v.Cantidad) })
            .ToDictionaryAsync(x => x.Code, x => x.Total, ct);

        return plantas.Select(p =>
        {
            var stock = stocks.GetValueOrDefault(p.Code);
            var res = reservas.GetValueOrDefault(p.Code);
            return new StockMaquinaAlmacenResponse
            {
                PlantaCode = p.Code, PlantaName = p.Name, Stock = stock, Reservado = res, Disponible = stock - res
            };
        }).ToList();
    }

    public async Task<MaquinaStockResponse> Handle(SetMaquinaPlantaStockCommand r, CancellationToken ct)
    {
        var planta = r.PlantaCode.Trim().ToUpperInvariant();
        var maquina = r.MaquinaCode.Trim().ToUpperInvariant();

        if (r.Cantidad < 0)
            throw new InvalidOperationException("El stock no puede ser negativo.");

        var existe = await _uow.Mantenimiento.Catalogos.Maquinas.Query().AnyAsync(x => x.Code == maquina, ct);
        if (!existe) throw new KeyNotFoundException($"La máquina/herramienta {maquina} no existe.");

        var reservado = await ValeMaquinaRules.ReservadoAsync(_uow, planta, maquina, null, ct);
        if (r.Cantidad < reservado)
            throw new InvalidOperationException(
                $"El stock ({r.Cantidad:0.##}) no puede ser menor a lo pendiente de devolución ({reservado:0.##}).");

        var fila = await _uow.Mantenimiento.Maestros.MaquinasPlanta.Query()
            .FirstOrDefaultAsync(x => x.PlantaCode == planta && x.MaquinaCode == maquina, ct);

        if (r.Cantidad == 0)
        {
            // Stock 0 = el almacén ya no maneja esta máquina: se elimina la fila (reservado ya se validó arriba).
            if (fila is not null)
            {
                _uow.Mantenimiento.Maestros.MaquinasPlanta.Remove(fila);
                await _uow.SaveChangesAsync(ct);
            }
            return await ValeMaquinaRules.StockAsync(_uow, planta, maquina, null, ct);
        }

        if (fila is null)
            await _uow.Mantenimiento.Maestros.MaquinasPlanta.AddAsync(
                new MaquinaPlanta { PlantaCode = planta, MaquinaCode = maquina, Cantidad = r.Cantidad }, ct);
        else
        {
            fila.Cantidad = r.Cantidad;
            _uow.Mantenimiento.Maestros.MaquinasPlanta.Update(fila);
        }

        await _uow.SaveChangesAsync(ct);
        return await ValeMaquinaRules.StockAsync(_uow, planta, maquina, null, ct);
    }
}
