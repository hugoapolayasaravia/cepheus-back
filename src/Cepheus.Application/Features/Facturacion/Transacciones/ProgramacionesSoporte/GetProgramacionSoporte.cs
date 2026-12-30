using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.Programaciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesSoporte;

public sealed class FrecuenciaSoporteResponse
{
    public string Code { get; set; } = default!;
    public int Minutes { get; set; }
    public string Name { get; set; } = default!;
}

public sealed class CoordinadorSoporteResponse
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}

public sealed class CuadranteSoporteResponse
{
    public string Code { get; set; } = default!;
    public string District { get; set; } = default!;
    public string Reference { get; set; } = default!;
    public List<CuadrantePlantaSoporteResponse> Plantas { get; set; } = new();
}

public sealed class CuadrantePlantaSoporteResponse
{
    public string PlantCode { get; set; } = default!;
    public decimal DistanceKm { get; set; }
}

public sealed class TurnoSoporteResponse
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string From { get; set; } = default!;
    public string To { get; set; } = default!;
}

public sealed class TipoBombaSoporteResponse
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}

public sealed class BombaSoporteResponse
{
    public string Code { get; set; } = default!;
    public string TipoBombaCode { get; set; } = default!;
    public string TipoBombaName { get; set; } = default!;
}

/// <summary>Catálogos de apoyo de la programación (todo en una llamada; son tablas chicas).</summary>
public sealed class ProgramacionSoporteResponse
{
    public List<FrecuenciaSoporteResponse> Frecuencias { get; set; } = new();
    public List<CoordinadorSoporteResponse> Coordinadores { get; set; } = new();
    public List<CuadranteSoporteResponse> Cuadrantes { get; set; } = new();
    public List<TurnoSoporteResponse> Turnos { get; set; } = new();
    public List<TipoBombaSoporteResponse> TiposBomba { get; set; } = new();
    public List<BombaSoporteResponse> Bombas { get; set; } = new();
}

public sealed class GetProgramacionSoporteQuery : IRequest<ProgramacionSoporteResponse>
{
}

public sealed class GetProgramacionSoporteQueryHandler
    : IRequestHandler<GetProgramacionSoporteQuery, ProgramacionSoporteResponse>
{
    private readonly IUnitOfWork _uow;

    public GetProgramacionSoporteQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ProgramacionSoporteResponse> Handle(GetProgramacionSoporteQuery request, CancellationToken ct)
    {
        var cat = _uow.Facturacion.Catalogos;

        var frecuencias = await cat.FrecuenciasDespacho.Query().AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.Minutes).ThenBy(x => x.Code).ToListAsync(ct);

        var coordinadores = await cat.CoordinadoresDespacho.Query().AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(ct);

        var cuadrantes = await cat.CuadrantesZona.Query().AsNoTracking()
            .Include(x => x.Plantas)
            .Where(x => x.IsActive).OrderBy(x => x.Code).ToListAsync(ct);

        var tipos = await cat.TiposBomba.Query().AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.Code).ToListAsync(ct);

        var bombas = await cat.BombasConcreto.Query().AsNoTracking()
            .Include(x => x.TipoBomba)
            .Where(x => x.IsActive).OrderBy(x => x.TipoBombaCode).ThenBy(x => x.Code).ToListAsync(ct);

        return new ProgramacionSoporteResponse
        {
            Frecuencias = frecuencias.Select(f => new FrecuenciaSoporteResponse
            {
                Code = f.Code,
                Minutes = f.Minutes,
                Name = $"{f.Minutes} Min"
            }).ToList(),
            Coordinadores = coordinadores.Select(c => new CoordinadorSoporteResponse { Code = c.Code, Name = c.Name }).ToList(),
            Cuadrantes = cuadrantes.Select(c => new CuadranteSoporteResponse
            {
                Code = c.Code,
                District = c.District,
                Reference = c.Reference,
                Plantas = c.Plantas.OrderBy(p => p.PlantCode)
                    .Select(p => new CuadrantePlantaSoporteResponse { PlantCode = p.PlantCode, DistanceKm = p.DistanceKm })
                    .ToList()
            }).ToList(),
            Turnos = new List<TurnoSoporteResponse>
            {
                new() { Code = TiemposRules.TurnoCode(TurnoDespacho.Manana), Name = "Mañana", From = "05:00", To = "13:00" },
                new() { Code = TiemposRules.TurnoCode(TurnoDespacho.Tarde), Name = "Tarde", From = "13:01", To = "23:00" },
                new() { Code = TiemposRules.TurnoCode(TurnoDespacho.Noche), Name = "Noche", From = "23:01", To = "04:59" }
            },
            TiposBomba = tipos.Select(t => new TipoBombaSoporteResponse { Code = t.Code, Name = t.Name }).ToList(),
            Bombas = bombas.Select(b => new BombaSoporteResponse
            {
                Code = b.Code,
                TipoBombaCode = b.TipoBombaCode,
                TipoBombaName = b.TipoBomba.Name
            }).ToList()
        };
    }
}
