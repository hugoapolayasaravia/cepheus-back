using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesOtros.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesOtros.CartaDespachoOtros;

/// <summary>Carta de despacho (PB: rpt_carta_despacho / SP ges_programacion_carta_despacho; productos de tipo 18).</summary>
public sealed class CartaDespachoLineaResponse
{
    public string ProductoName { get; set; } = default!;
    public string UnitName { get; set; } = default!;
    public decimal Quantity { get; set; }
}

public sealed class CartaDespachoResponse
{
    public string ProgramacionCode { get; set; } = default!;
    public string OrdenTrabajoCode { get; set; } = default!;
    public DateTime ProgramDate { get; set; }
    public string PlantCode { get; set; } = default!;
    public string? PlantName { get; set; }
    public string? PlantLegalName { get; set; }
    public string ClienteName { get; set; } = default!;
    public string? ClienteDocument { get; set; }
    public string ObraName { get; set; } = default!;
    public string Address { get; set; } = default!;
    /// <summary>Distrito/Provincia/Departamento de la obra.</summary>
    public string? Ubigeo { get; set; }
    public string? BrickKilnNumber { get; set; }
    public List<CartaDespachoLineaResponse> Lineas { get; set; } = new();
}

public sealed class GetCartaDespachoOtrosQuery : IRequest<CartaDespachoResponse>
{
    public string Code { get; set; } = default!;
}

public sealed class GetCartaDespachoOtrosQueryHandler : IRequestHandler<GetCartaDespachoOtrosQuery, CartaDespachoResponse>
{
    public const string ProductoTipoCarta = "18";
    private readonly IUnitOfWork _uow;
    public GetCartaDespachoOtrosQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CartaDespachoResponse> Handle(GetCartaDespachoOtrosQuery request, CancellationToken ct)
    {
        var code = ProgramacionOtrosRules.NormalizeCode(request.Code);

        var p = await _uow.Facturacion.Transacciones.ProgramacionesOtros
            .Query().AsNoTracking()
            .Include(x => x.Planta)
            .Include(x => x.OrdenTrabajo).ThenInclude(o => o.Cliente)
            .Include(x => x.OrdenTrabajo).ThenInclude(o => o.Obra).ThenInclude(b => b.Ubigeo)
            .Include(x => x.OrdenTrabajo).ThenInclude(o => o.Detalles).ThenInclude(d => d.Producto).ThenInclude(pr => pr.Unit)
            .Include(x => x.Detalles)
            .FirstOrDefaultAsync(x => x.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación {code} no existe.");

        var ot = p.OrdenTrabajo;
        var obra = ot.Obra;

        var lineas = p.Detalles
            .Select(d => (Line: d, Ot: ot.Detalles.FirstOrDefault(x => x.Item == d.Item)))
            .Where(x => x.Ot is not null && x.Ot.ProductoTipoCode == ProductoTipoCarta)
            .Select(x => new CartaDespachoLineaResponse
            {
                ProductoName = x.Ot!.Producto.Name,
                UnitName = x.Ot.Producto.Unit.Name,
                Quantity = x.Line.Quantity
            })
            .ToList();

        return new CartaDespachoResponse
        {
            ProgramacionCode = p.Code,
            OrdenTrabajoCode = ot.Code,
            ProgramDate = p.ProgramDate,
            PlantCode = p.PlantCode,
            PlantName = p.Planta.Name,
            PlantLegalName = p.Planta.LegalName,
            ClienteName = ot.Cliente.Name,
            ClienteDocument = ot.Cliente.DocumentNumber,
            ObraName = obra.Description,
            Address = string.IsNullOrWhiteSpace(obra.DeliveryAddress) ? obra.Address : obra.DeliveryAddress,
            Ubigeo = obra.Ubigeo is null ? null : $"{obra.Ubigeo.District.Trim()}/{obra.Ubigeo.Province.Trim()}/{obra.Ubigeo.Department.Trim()}",
            BrickKilnNumber = p.BrickKilnNumber,
            Lineas = lineas
        };
    }
}

// ------------------------------------------------ Correlativo de ladrillera

public sealed class CorrelativoLadrilleraResponse
{
    public string ProgramacionCode { get; set; } = default!;
    public string PlantCode { get; set; } = default!;
    /// <summary>Correlativo (5 dígitos) que se asignará o que se asignó.</summary>
    public string Number { get; set; } = default!;
    public string? CurrentNumber { get; set; }
}

internal static class LadrilleraRules
{
    /// <summary>PB: mplantas.numero_lad + 1 (aquí: el mayor asignado en la planta + 1).</summary>
    public static async Task<string> NextAsync(IUnitOfWork uow, string plantCode, CancellationToken ct)
    {
        var numbers = await uow.Facturacion.Transacciones.ProgramacionesOtros
            .Query().AsNoTracking()
            .Where(x => x.PlantCode == plantCode && x.BrickKilnNumber != null)
            .Select(x => x.BrickKilnNumber!)
            .ToListAsync(ct);

        var max = 0;
        foreach (var n in numbers)
        {
            if (int.TryParse(n.Trim(), out var v) && v > max) max = v;
        }

        return (max + 1).ToString().PadLeft(5, '0');
    }
}

/// <summary>Muestra el correlativo que se asignaría (para el mensaje de confirmación).</summary>
public sealed class GetSiguienteCorrelativoLadrilleraQuery : IRequest<CorrelativoLadrilleraResponse>
{
    public string Code { get; set; } = default!;
}

public sealed class GetSiguienteCorrelativoLadrilleraQueryHandler
    : IRequestHandler<GetSiguienteCorrelativoLadrilleraQuery, CorrelativoLadrilleraResponse>
{
    private readonly IUnitOfWork _uow;
    public GetSiguienteCorrelativoLadrilleraQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CorrelativoLadrilleraResponse> Handle(GetSiguienteCorrelativoLadrilleraQuery request, CancellationToken ct)
    {
        var code = ProgramacionOtrosRules.NormalizeCode(request.Code);
        var p = await _uow.Facturacion.Transacciones.ProgramacionesOtros
            .Query().AsNoTracking().FirstOrDefaultAsync(x => x.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación {code} no existe.");

        return new CorrelativoLadrilleraResponse
        {
            ProgramacionCode = p.Code,
            PlantCode = p.PlantCode,
            Number = await LadrilleraRules.NextAsync(_uow, p.PlantCode, ct),
            CurrentNumber = p.BrickKilnNumber
        };
    }
}

public sealed class AsignarCorrelativoLadrilleraCommand : IRequest<CorrelativoLadrilleraResponse>
{
    public string Code { get; set; } = default!;
}

public sealed class AsignarCorrelativoLadrilleraCommandHandler
    : IRequestHandler<AsignarCorrelativoLadrilleraCommand, CorrelativoLadrilleraResponse>
{
    private readonly IUnitOfWork _uow;
    public AsignarCorrelativoLadrilleraCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<CorrelativoLadrilleraResponse> Handle(AsignarCorrelativoLadrilleraCommand request, CancellationToken ct)
    {
        var code = ProgramacionOtrosRules.NormalizeCode(request.Code);
        var p = await _uow.Facturacion.Transacciones.ProgramacionesOtros
            .Query().FirstOrDefaultAsync(x => x.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación {code} no existe.");

        if (p.Status == EstadoProgramacion.Anulada)
        {
            throw new InvalidOperationException($"La programación {code} está anulada.");
        }

        p.BrickKilnNumber = await LadrilleraRules.NextAsync(_uow, p.PlantCode, ct);
        await _uow.SaveChangesAsync(ct);

        return new CorrelativoLadrilleraResponse
        {
            ProgramacionCode = p.Code,
            PlantCode = p.PlantCode,
            Number = p.BrickKilnNumber,
            CurrentNumber = p.BrickKilnNumber
        };
    }
}
