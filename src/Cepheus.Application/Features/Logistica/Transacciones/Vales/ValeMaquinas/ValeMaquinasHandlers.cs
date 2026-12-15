using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.Vales.Common;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.Vales.ValeMaquinas;

/// <summary>Reglas y consultas compartidas de máquinas/herramientas prestadas.</summary>
public static class ValeMaquinaRules
{
    public static string Hora(string? hora)
    {
        var h = (hora ?? "").Trim();
        if (h.Length == 0) return DateTime.Now.ToString("HH:mm");
        if (!TimeSpan.TryParse(h, out var t) || t < TimeSpan.Zero || t >= TimeSpan.FromHours(24))
            throw new InvalidOperationException("La hora debe tener formato HH:mm.");
        return t.ToString(@"hh\:mm");
    }

    /// <summary>
    /// Cantidad retirada sin devolver en el almacén (legacy Logi_sp_Consulta_Pendiente_Maquinas).
    /// No cuenta vales anulados. exceptoVale excluye la línea propia al modificar.
    /// </summary>
    public static async Task<decimal> ReservadoAsync(
        IUnitOfWork uow, string planta, string maquina, string? exceptoVale, CancellationToken ct)
    {
        var q = uow.Logistica.Transacciones.ValeMaquinas.Query()
            .Where(x => x.PlantaCode == planta
                        && x.MaquinaCode == maquina
                        && x.Estado == EstadoValeMaquina.Retirada
                        && x.Vale.Estado != EstadoVale.Anulado);
        if (!string.IsNullOrEmpty(exceptoVale)) q = q.Where(x => x.ValeCode != exceptoVale);
        return await q.SumAsync(x => (decimal?)x.Cantidad, ct) ?? 0m;
    }

    public static async Task<MaquinaStockResponse> StockAsync(
        IUnitOfWork uow, string planta, string maquina, string? exceptoVale, CancellationToken ct)
    {
        var m = await uow.Mantenimiento.Catalogos.Maquinas.Query()
            .FirstOrDefaultAsync(x => x.Code == maquina, ct)
            ?? throw new KeyNotFoundException($"La máquina/herramienta {maquina} no existe.");

        var stock = await uow.Mantenimiento.Maestros.MaquinasPlanta.Query()
            .Where(x => x.PlantaCode == planta && x.MaquinaCode == maquina)
            .Select(x => (decimal?)x.Cantidad).FirstOrDefaultAsync(ct) ?? 0m;

        var reservado = await ReservadoAsync(uow, planta, maquina, exceptoVale, ct);

        return new MaquinaStockResponse
        {
            PlantaCode = planta,
            MaquinaCode = maquina,
            MaquinaName = m.Name,
            Stock = stock,
            Reservado = reservado,
            Disponible = stock - reservado
        };
    }

    public static async Task<List<ValeMaquinaResponse>> ListAsync(
        IUnitOfWork uow, string planta, string vale, CancellationToken ct)
    {
        var rows = await uow.Logistica.Transacciones.ValeMaquinas.Query()
            .AsNoTracking()
            .Include(x => x.Maquina)
            .Where(x => x.PlantaCode == planta && x.ValeCode == vale)
            .OrderBy(x => x.MaquinaCode)
            .ToListAsync(ct);

        return rows.Select(x => new ValeMaquinaResponse
        {
            PlantaCode = x.PlantaCode,
            ValeCode = x.ValeCode,
            MaquinaCode = x.MaquinaCode,
            MaquinaName = x.Maquina.Name,
            FechaProceso = x.FechaProceso,
            Cantidad = x.Cantidad,
            Hora = x.Hora,
            Estado = x.Estado,
            EstadoName = x.Estado == EstadoValeMaquina.Retirada ? "Retirada" : "Devuelta"
        }).ToList();
    }

    public static async Task ValidarCantidadAsync(
        IUnitOfWork uow, string planta, string maquina, string vale, decimal cantidad, CancellationToken ct)
    {
        if (cantidad <= 0)
            throw new InvalidOperationException("La cantidad debe ser mayor a cero.");

        var info = await StockAsync(uow, planta, maquina, vale, ct);
        if (cantidad > info.Disponible)
            throw new InvalidOperationException(
                $"La cantidad ({cantidad:0.##}) supera lo disponible ({info.Disponible:0.##}) de {info.MaquinaName}. " +
                $"Stock {info.Stock:0.##}, pendiente de devolución {info.Reservado:0.##}.");
    }
}

public sealed class ValeMaquinasHandlers :
    IRequestHandler<ListValeMaquinasQuery, List<ValeMaquinaResponse>>,
    IRequestHandler<GetMaquinaStockQuery, MaquinaStockResponse>,
    IRequestHandler<GetMaquinaReservasQuery, List<MaquinaReservaResponse>>,
    IRequestHandler<CreateValeMaquinaCommand, List<ValeMaquinaResponse>>,
    IRequestHandler<UpdateValeMaquinaCommand, List<ValeMaquinaResponse>>,
    IRequestHandler<DeleteValeMaquinaCommand, List<ValeMaquinaResponse>>,
    IRequestHandler<DevolverValeMaquinaCommand, List<ValeMaquinaResponse>>
{
    private readonly IUnitOfWork _uow;

    public ValeMaquinasHandlers(IUnitOfWork uow) => _uow = uow;

    public async Task<List<ValeMaquinaResponse>> Handle(ListValeMaquinasQuery r, CancellationToken ct)
        => await ValeMaquinaRules.ListAsync(
            _uow, ValeRules.Normalize(r.PlantaCode), ValeRules.Normalize(r.ValeCode), ct);

    public async Task<MaquinaStockResponse> Handle(GetMaquinaStockQuery r, CancellationToken ct)
        => await ValeMaquinaRules.StockAsync(
            _uow, ValeRules.Normalize(r.PlantaCode), ValeRules.Normalize(r.MaquinaCode),
            ValeRules.NormalizeOrNull(r.ValeCode), ct);

    public async Task<List<MaquinaReservaResponse>> Handle(GetMaquinaReservasQuery r, CancellationToken ct)
    {
        var planta = ValeRules.Normalize(r.PlantaCode);
        var maquina = ValeRules.Normalize(r.MaquinaCode);

        var rows = await _uow.Logistica.Transacciones.ValeMaquinas.Query()
            .AsNoTracking()
            .Where(x => x.PlantaCode == planta && x.MaquinaCode == maquina
                        && x.Estado == EstadoValeMaquina.Retirada
                        && x.Vale.Estado != EstadoVale.Anulado)
            .OrderByDescending(x => x.ValeCode)
            .Select(x => new
            {
                x.ValeCode, x.FechaProceso, x.Hora, x.Cantidad,
                x.Vale.TrabajadorCode, x.Vale.Trabajador.FirstNames, x.Vale.Trabajador.PaternalSurname
            })
            .ToListAsync(ct);

        return rows.Select(x => new MaquinaReservaResponse
        {
            ValeCode = x.ValeCode,
            FechaProceso = x.FechaProceso,
            Hora = x.Hora,
            Cantidad = x.Cantidad,
            TrabajadorCode = x.TrabajadorCode,
            TrabajadorName = ValeMapper.NombreTrabajador(x.FirstNames, x.PaternalSurname)
        }).ToList();
    }

    public async Task<List<ValeMaquinaResponse>> Handle(CreateValeMaquinaCommand r, CancellationToken ct)
    {
        var planta = ValeRules.Normalize(r.PlantaCode);
        var code = ValeRules.Normalize(r.ValeCode);
        var maquina = ValeRules.Normalize(r.MaquinaCode);

        var vale = await ValeReader.LoadForUpdateAsync(_uow, planta, code, ct);
        ValeRules.EnsureEditable(vale, "agregar máquinas o herramientas");

        var existe = await _uow.Logistica.Transacciones.ValeMaquinas.Query()
            .AnyAsync(x => x.PlantaCode == planta && x.ValeCode == code && x.MaquinaCode == maquina, ct);
        if (existe)
            throw new InvalidOperationException(
                $"La máquina/herramienta {maquina} ya está registrada en el Vale {planta}/{code}.");

        await ValeMaquinaRules.ValidarCantidadAsync(_uow, planta, maquina, code, r.Cantidad, ct);

        await _uow.Logistica.Transacciones.ValeMaquinas.AddAsync(new ValeMaquina
        {
            PlantaCode = planta,
            ValeCode = code,
            MaquinaCode = maquina,
            FechaProceso = r.FechaProceso.Date,
            Cantidad = r.Cantidad,
            Hora = ValeMaquinaRules.Hora(r.Hora),
            Estado = EstadoValeMaquina.Retirada
        }, ct);

        await ValeReader.SaveAsync(_uow, ct);
        return await ValeMaquinaRules.ListAsync(_uow, planta, code, ct);
    }

    public async Task<List<ValeMaquinaResponse>> Handle(UpdateValeMaquinaCommand r, CancellationToken ct)
    {
        var planta = ValeRules.Normalize(r.PlantaCode);
        var code = ValeRules.Normalize(r.ValeCode);
        var maquina = ValeRules.Normalize(r.MaquinaCode);

        var vale = await ValeReader.LoadForUpdateAsync(_uow, planta, code, ct);
        ValeRules.EnsureEditable(vale, "modificar máquinas o herramientas");

        var linea = await Buscar(planta, code, maquina, ct);
        if (linea.Estado == EstadoValeMaquina.Devuelta)
            throw new InvalidOperationException("La herramienta ya fue devuelta; no se puede modificar.");

        await ValeMaquinaRules.ValidarCantidadAsync(_uow, planta, maquina, code, r.Cantidad, ct);

        linea.FechaProceso = r.FechaProceso.Date;
        linea.Cantidad = r.Cantidad;
        linea.Hora = ValeMaquinaRules.Hora(r.Hora);
        _uow.Logistica.Transacciones.ValeMaquinas.Update(linea);

        await ValeReader.SaveAsync(_uow, ct);
        return await ValeMaquinaRules.ListAsync(_uow, planta, code, ct);
    }

    public async Task<List<ValeMaquinaResponse>> Handle(DeleteValeMaquinaCommand r, CancellationToken ct)
    {
        var planta = ValeRules.Normalize(r.PlantaCode);
        var code = ValeRules.Normalize(r.ValeCode);
        var maquina = ValeRules.Normalize(r.MaquinaCode);

        var vale = await ValeReader.LoadForUpdateAsync(_uow, planta, code, ct);
        ValeRules.EnsureEditable(vale, "eliminar máquinas o herramientas");

        var linea = await Buscar(planta, code, maquina, ct);
        _uow.Logistica.Transacciones.ValeMaquinas.Remove(linea);

        await ValeReader.SaveAsync(_uow, ct);
        return await ValeMaquinaRules.ListAsync(_uow, planta, code, ct);
    }

    public async Task<List<ValeMaquinaResponse>> Handle(DevolverValeMaquinaCommand r, CancellationToken ct)
    {
        var planta = ValeRules.Normalize(r.PlantaCode);
        var code = ValeRules.Normalize(r.ValeCode);
        var maquina = ValeRules.Normalize(r.MaquinaCode);

        var vale = await ValeReader.LoadForUpdateAsync(_uow, planta, code, ct);
        if (vale.Estado == EstadoVale.Anulado)
            throw new InvalidOperationException("El Vale de Salida está anulado.");

        var linea = await Buscar(planta, code, maquina, ct);
        if (linea.Estado == EstadoValeMaquina.Devuelta)
            throw new InvalidOperationException("La herramienta ya fue devuelta.");

        linea.Estado = EstadoValeMaquina.Devuelta;
        _uow.Logistica.Transacciones.ValeMaquinas.Update(linea);

        await ValeReader.SaveAsync(_uow, ct);
        return await ValeMaquinaRules.ListAsync(_uow, planta, code, ct);
    }

    private async Task<ValeMaquina> Buscar(string planta, string vale, string maquina, CancellationToken ct)
        => await _uow.Logistica.Transacciones.ValeMaquinas.Query()
               .FirstOrDefaultAsync(x => x.PlantaCode == planta && x.ValeCode == vale && x.MaquinaCode == maquina, ct)
           ?? throw new KeyNotFoundException(
               $"La máquina/herramienta {maquina} no está en el Vale de Salida {planta}/{vale}.");
}
