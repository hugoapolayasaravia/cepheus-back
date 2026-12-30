using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.Programaciones.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.TiemposBomba;

/// <summary>Tiempos de la bomba de una programación de Concreto (legacy THorasBomba / pr_sp_AgregaTHorasBomba).</summary>
public sealed class TiemposBombaResponse
{
    public string ProgramacionCode { get; set; } = default!;
    public DateTime ProgramDate { get; set; }
    public string ProgramTime { get; set; } = default!;
    public EstadoProgramacion ProgramacionStatus { get; set; }
    public string OrdenTrabajoCode { get; set; } = default!;
    public string? PumpCode { get; set; }
    public bool HasTiempos { get; set; }

    public string Turn { get; set; } = default!;
    public string? PlantDeparture { get; set; }
    public string? WorkArrival { get; set; }
    public string? SetupStart { get; set; }
    public string? SetupEnd { get; set; }
    public string? PumpingStart { get; set; }
    public string? PumpingEnd { get; set; }
    public string? TeardownStart { get; set; }
    public string? TeardownEnd { get; set; }
    public string? WorkDeparture { get; set; }
    public string? PlantArrival { get; set; }
    public string? Observations { get; set; }
}

public sealed class TiemposBombaFields
{
    public string Turn { get; set; } = default!;
    public string? PlantDeparture { get; set; }
    public string? WorkArrival { get; set; }
    public string? SetupStart { get; set; }
    public string? SetupEnd { get; set; }
    public string? PumpingStart { get; set; }
    public string? PumpingEnd { get; set; }
    public string? TeardownStart { get; set; }
    public string? TeardownEnd { get; set; }
    public string? WorkDeparture { get; set; }
    public string? PlantArrival { get; set; }
    public string? Observations { get; set; }
}

public static class TiemposBombaReader
{
    public static async Task<TiemposBombaResponse> GetAsync(IUnitOfWork uow, string code, CancellationToken ct)
    {
        var p = await uow.Facturacion.Transacciones.ProgramacionesConcreto.Query().AsNoTracking()
            .Include(x => x.Detalles)
            .FirstOrDefaultAsync(x => x.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación de Concreto {code} no existe.");

        var t = await uow.Facturacion.Transacciones.ProgramacionesConcretoTiemposBomba.Query().AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProgramacionCode == code, ct);

        var r = new TiemposBombaResponse
        {
            ProgramacionCode = p.Code,
            ProgramDate = p.ProgramDate,
            ProgramTime = p.ProgramTime,
            ProgramacionStatus = p.Status,
            OrdenTrabajoCode = p.OrdenTrabajoCode,
            PumpCode = p.Detalles.Select(d => d.PumpCode).FirstOrDefault(x => !string.IsNullOrEmpty(x)),
            HasTiempos = t is not null,
            Turn = t is null ? GuiasTiempos.GuiaTiemposReader.SuggestTurn(p.ProgramTime) : TiemposRules.TurnoCode(t.Turn)
        };

        if (t is not null)
        {
            r.PlantDeparture = TiemposRules.Format(t.PlantDeparture);
            r.WorkArrival = TiemposRules.Format(t.WorkArrival);
            r.SetupStart = TiemposRules.Format(t.SetupStart);
            r.SetupEnd = TiemposRules.Format(t.SetupEnd);
            r.PumpingStart = TiemposRules.Format(t.PumpingStart);
            r.PumpingEnd = TiemposRules.Format(t.PumpingEnd);
            r.TeardownStart = TiemposRules.Format(t.TeardownStart);
            r.TeardownEnd = TiemposRules.Format(t.TeardownEnd);
            r.WorkDeparture = TiemposRules.Format(t.WorkDeparture);
            r.PlantArrival = TiemposRules.Format(t.PlantArrival);
            r.Observations = t.Observations;
        }

        return r;
    }
}

public sealed class GetTiemposBombaQuery : IRequest<TiemposBombaResponse>
{
    public string Code { get; set; } = default!;
}

public sealed class GetTiemposBombaQueryHandler : IRequestHandler<GetTiemposBombaQuery, TiemposBombaResponse>
{
    private readonly IUnitOfWork _uow;
    public GetTiemposBombaQueryHandler(IUnitOfWork uow) => _uow = uow;

    public Task<TiemposBombaResponse> Handle(GetTiemposBombaQuery request, CancellationToken ct)
        => TiemposBombaReader.GetAsync(_uow, ProgramacionConcretoRules.NormalizeCode(request.Code), ct);
}

public sealed class SaveTiemposBombaCommand : IRequest<TiemposBombaResponse>
{
    public string Code { get; set; } = default!;
    public TiemposBombaFields Data { get; set; } = default!;
}

public sealed class SaveTiemposBombaCommandValidator : AbstractValidator<SaveTiemposBombaCommand>
{
    public SaveTiemposBombaCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(8);
        RuleFor(x => x.Data).NotNull();
        When(x => x.Data is not null, () =>
        {
            RuleFor(x => x.Data.Turn).NotEmpty().WithMessage("Seleccione un turno...");
            RuleFor(x => x.Data.Observations).MaximumLength(200);
        });
    }
}

public sealed class SaveTiemposBombaCommandHandler : IRequestHandler<SaveTiemposBombaCommand, TiemposBombaResponse>
{
    private readonly IUnitOfWork _uow;
    public SaveTiemposBombaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<TiemposBombaResponse> Handle(SaveTiemposBombaCommand request, CancellationToken ct)
    {
        var code = ProgramacionConcretoRules.NormalizeCode(request.Code);
        var d = request.Data;

        var exists = await _uow.Facturacion.Transacciones.ProgramacionesConcreto.Query().AsNoTracking()
            .AnyAsync(x => x.Code == code, ct);

        if (!exists)
        {
            throw new KeyNotFoundException($"La programación de Concreto {code} no existe.");
        }

        var turn = TiemposRules.ParseTurno(d.Turn);

        var row = await _uow.Facturacion.Transacciones.ProgramacionesConcretoTiemposBomba.Query()
            .FirstOrDefaultAsync(x => x.ProgramacionCode == code, ct);

        if (row is null)
        {
            row = new ProgramacionConcretoTiemposBomba { ProgramacionCode = code };
            await _uow.Facturacion.Transacciones.ProgramacionesConcretoTiemposBomba.AddAsync(row, ct);
        }

        row.Turn = turn;
        row.PlantDeparture = TiemposRules.ParseHora(d.PlantDeparture, "Salida de Planta");
        row.WorkArrival = TiemposRules.ParseHora(d.WorkArrival, "Llegada a Obra");
        row.SetupStart = TiemposRules.ParseHora(d.SetupStart, "Inicio de Instalación");
        row.SetupEnd = TiemposRules.ParseHora(d.SetupEnd, "Fin de Instalación");
        row.PumpingStart = TiemposRules.ParseHora(d.PumpingStart, "Inicio de Bombeo");
        row.PumpingEnd = TiemposRules.ParseHora(d.PumpingEnd, "Fin de Bombeo");
        row.TeardownStart = TiemposRules.ParseHora(d.TeardownStart, "Inicio de Desinstalación");
        row.TeardownEnd = TiemposRules.ParseHora(d.TeardownEnd, "Fin de Desinstalación");
        row.WorkDeparture = TiemposRules.ParseHora(d.WorkDeparture, "Salida de Obra");
        row.PlantArrival = TiemposRules.ParseHora(d.PlantArrival, "Llegada a Planta");
        row.Observations = OrdenTrabajoVentaRules.NormalizeText(d.Observations);

        await ProgramacionOrdenTrabajo.SaveAsync(_uow, "los tiempos de la bomba", ct);

        return await TiemposBombaReader.GetAsync(_uow, code, ct);
    }
}
