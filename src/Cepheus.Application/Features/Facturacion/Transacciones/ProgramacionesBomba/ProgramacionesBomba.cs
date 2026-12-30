using System.Globalization;
using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.Programaciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesBomba;

// ---------------------------------------------------------------- DTO

public class ProgramacionBombaFields
{
    public DateTime ProgramDate { get; set; }

    /// <summary>Hora de inicio "HH:mm" (obligatoria).</summary>
    public string ProgramTime { get; set; } = default!;

    /// <summary>M, T o N (obligatorio).</summary>
    public string Turn { get; set; } = default!;

    public string PumpCode { get; set; } = default!;
    public string ClienteCode { get; set; } = default!;
    public string ObraCode { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string? UbigeoCode { get; set; }
    public decimal Volume { get; set; }
    public string ElementoCode { get; set; } = default!;
    public string FrequencyCode { get; set; } = default!;
    public int Tubes { get; set; }
    public int Supports { get; set; }

    /// <summary>Código del trabajador coordinador.</summary>
    public string CoordinatorCode { get; set; } = default!;

    public string? Observations { get; set; }
}

public sealed class ProgramacionBombaResponse
{
    public string Code { get; set; } = default!;
    public DateTime ProgramDate { get; set; }
    public string ProgramTime { get; set; } = default!;
    public string Turn { get; set; } = default!;
    public string PumpCode { get; set; } = default!;
    public string ClienteCode { get; set; } = default!;
    public string? ClienteName { get; set; }
    public string ObraCode { get; set; } = default!;
    public string? ObraName { get; set; }
    public string Address { get; set; } = default!;
    public string? UbigeoCode { get; set; }
    public decimal Volume { get; set; }
    public string ElementoCode { get; set; } = default!;
    public string? ElementoName { get; set; }
    public string FrequencyCode { get; set; } = default!;
    public int? FrequencyMinutes { get; set; }
    public int Tubes { get; set; }
    public int Supports { get; set; }
    public string CoordinatorCode { get; set; } = default!;
    public string? CoordinatorName { get; set; }
    public string? Observations { get; set; }
    public string EstimatedDuration { get; set; } = default!;
    public string EstimatedEnd { get; set; } = default!;
    public EstadoProgramacion Status { get; set; }
    public bool CanModify { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = default!;
}

// ---------------------------------------------------------------- REGLAS

public static class ProgramacionBombaRules
{
    public const int CodeLength = 8;
    private const decimal M3PorViaje = 6.5m;

    public static string NormalizeCode(string value) => ProgramacionOrdenTrabajo.NormalizeCode(value, CodeLength);

    /// <summary>Correlativo de 8 dígitos (fn_NuevaProgramacion_Bomba).</summary>
    public static async Task<string> NextCodeAsync(IUnitOfWork uow, CancellationToken ct)
    {
        var last = await uow.Facturacion.Transacciones.ProgramacionesBomba.Query().AsNoTracking()
            .OrderByDescending(x => x.Code).Select(x => x.Code).FirstOrDefaultAsync(ct);

        var next = last is not null && int.TryParse(last, NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n + 1 : 1;

        if (next > 99999999)
        {
            throw new InvalidOperationException("Se agotó el correlativo de Programaciones de Bomba.");
        }

        return next.ToString(CultureInfo.InvariantCulture).PadLeft(CodeLength, '0');
    }

    /// <summary>Decimal de horas -> "hh:mm" (hora dentro de 0-23, minutos redondeados).</summary>
    public static string DecimalToHour(decimal hours)
    {
        var totalMinutes = (int)Math.Round(hours * 60m, MidpointRounding.AwayFromZero);
        var h = totalMinutes / 60 % 24;
        var m = totalMinutes % 60;
        return $"{h:00}:{m:00}";
    }

    public static async Task ApplyAsync(IUnitOfWork uow, ProgramacionBomba p, ProgramacionBombaFields f, CancellationToken ct)
    {
        ProgramacionOrdenTrabajo.EnsureDateTime(f.ProgramDate, f.ProgramTime);

        var turn = TiemposRules.ParseTurno(f.Turn);

        var pumpCode = (f.PumpCode ?? string.Empty).Trim().ToUpperInvariant();

        if (pumpCode.Length == 0)
        {
            throw new InvalidOperationException("Bomba no registrada. Verificar...");
        }

        var pump = await uow.Facturacion.Catalogos.BombasConcreto.Query().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == pumpCode, ct)
            ?? throw new KeyNotFoundException($"La bomba {pumpCode} no existe.");

        if (!pump.IsActive)
        {
            throw new InvalidOperationException($"La bomba {pumpCode} está inactiva.");
        }

        var clienteCode = OrdenTrabajoVentaRules.NormalizeFixed(f.ClienteCode, 5);
        var obraCode = OrdenTrabajoVentaRules.NormalizeFixed(f.ObraCode, 3);

        var obra = await uow.Facturacion.Maestros.Obras.Query().AsNoTracking()
            .FirstOrDefaultAsync(o => o.ClienteCode == clienteCode && o.Code == obraCode, ct)
            ?? throw new KeyNotFoundException($"La obra {clienteCode}/{obraCode} no existe.");

        if (obra.Estado != EstadoObra.Activo)
        {
            throw new InvalidOperationException($"La obra {obraCode} no está activa.");
        }

        var address = (f.Address ?? string.Empty).Trim();

        if (address.Length == 0)
        {
            throw new InvalidOperationException("Dirección no registrada. Verificar...");
        }

        if (f.Volume < 0m)
        {
            throw new InvalidOperationException("Volumen no válido. Verificar...");
        }

        if (f.Tubes < 0)
        {
            throw new InvalidOperationException("# de Tubos no válido. Verificar...");
        }

        if (f.Supports < 0)
        {
            throw new InvalidOperationException("# de Apoyo no válido. Verificar...");
        }

        var elementoCode = OrdenTrabajoVentaRules.NormalizeFixed(f.ElementoCode, 2);

        var elemento = await uow.Facturacion.Catalogos.ElementosConcreto.Query().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == elementoCode, ct)
            ?? throw new KeyNotFoundException($"El elemento {elementoCode} no existe.");

        if (!elemento.IsActive)
        {
            throw new InvalidOperationException($"El elemento {elementoCode} está inactivo.");
        }

        var frequencyCode = OrdenTrabajoVentaRules.NormalizeFixed(f.FrequencyCode, 2);

        var frequency = await uow.Facturacion.Catalogos.FrecuenciasDespacho.Query().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == frequencyCode, ct)
            ?? throw new KeyNotFoundException($"La frecuencia {frequencyCode} no existe.");

        var coordinatorCode = OrdenTrabajoVentaRules.NormalizeFixed(f.CoordinatorCode, 5);

        var coordinatorExists = await uow.Rrhh.Maestros.Trabajadores.Query().AsNoTracking()
            .AnyAsync(t => t.Code == coordinatorCode, ct);

        if (!coordinatorExists)
        {
            throw new KeyNotFoundException($"El coordinador {coordinatorCode} no existe.");
        }

        // PB: f1 = (Volumen / 6.5) * minutos / 60 ; f2 = f1 + hora de inicio + 1  (se conserva tal cual).
        var f1 = f.Volume / M3PorViaje * frequency.Minutes / 60m;
        var startHour = int.Parse(f.ProgramTime.Trim().Substring(0, 2), CultureInfo.InvariantCulture);
        var f2 = f1 + startHour + 1;

        p.ProgramDate = f.ProgramDate.Date;
        p.ProgramTime = TimeOnly.ParseExact(f.ProgramTime.Trim(), "HH:mm", CultureInfo.InvariantCulture);
        p.Turn = turn;
        p.PumpCode = pumpCode;
        p.ClienteCode = clienteCode;
        p.ObraCode = obraCode;
        p.Address = address;
        p.UbigeoCode = string.IsNullOrWhiteSpace(f.UbigeoCode) ? null : f.UbigeoCode.Trim();
        p.Volume = f.Volume;
        p.ElementoCode = elementoCode;
        p.FrequencyCode = frequencyCode;
        p.Tubes = f.Tubes;
        p.Supports = f.Supports;
        p.CoordinatorCode = coordinatorCode;
        p.Observations = OrdenTrabajoVentaRules.NormalizeText(f.Observations);
        p.EstimatedDuration = DecimalToHour(f1);
        p.EstimatedEnd = DecimalToHour(f2);
    }

    public static async Task<ProgramacionBombaResponse> GetAsync(IUnitOfWork uow, string code, CancellationToken ct)
    {
        var p = await uow.Facturacion.Transacciones.ProgramacionesBomba.Query().AsNoTracking()
            .Include(x => x.Cliente)
            .Include(x => x.Obra)
            .Include(x => x.Elemento)
            .Include(x => x.Frequency)
            .Include(x => x.Coordinator)
            .FirstOrDefaultAsync(x => x.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación de bomba {code} no existe.");

        return Map(p);
    }

    public static string CoordinatorName(Cepheus.Domain.Rrhh.Maestros.Trabajador? t)
        => t is null ? string.Empty
            : string.Join(" ", new[] { t.PaternalSurname, t.MaternalSurname, t.FirstNames }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

    public static ProgramacionBombaResponse Map(ProgramacionBomba p) => new()
    {
        Code = p.Code,
        ProgramDate = p.ProgramDate,
        ProgramTime = p.ProgramTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        Turn = TiemposRules.TurnoCode(p.Turn),
        PumpCode = p.PumpCode,
        ClienteCode = p.ClienteCode,
        ClienteName = p.Cliente?.Name,
        ObraCode = p.ObraCode,
        ObraName = p.Obra?.Description,
        Address = p.Address,
        UbigeoCode = p.UbigeoCode,
        Volume = p.Volume,
        ElementoCode = p.ElementoCode,
        ElementoName = p.Elemento?.Name,
        FrequencyCode = p.FrequencyCode,
        FrequencyMinutes = p.Frequency?.Minutes,
        Tubes = p.Tubes,
        Supports = p.Supports,
        CoordinatorCode = p.CoordinatorCode,
        CoordinatorName = CoordinatorName(p.Coordinator),
        Observations = p.Observations,
        EstimatedDuration = p.EstimatedDuration,
        EstimatedEnd = p.EstimatedEnd,
        Status = p.Status,
        CanModify = p.Status == EstadoProgramacion.Pendiente,
        CreatedAt = p.CreatedAt,
        CreatedBy = p.CreatedBy,
        UpdatedAt = p.UpdatedAt,
        RowVersion = p.RowVersion
    };
}

// ---------------------------------------------------------------- VALIDADOR COMÚN

public sealed class ProgramacionBombaFieldsValidator : AbstractValidator<ProgramacionBombaFields>
{
    public ProgramacionBombaFieldsValidator()
    {
        RuleFor(x => x.ProgramTime).NotEmpty().MaximumLength(5);
        RuleFor(x => x.Turn).NotEmpty().WithMessage("Turno no registrado. Verificar...");
        RuleFor(x => x.PumpCode).NotEmpty().MaximumLength(6).WithMessage("Bomba no registrada. Verificar...");
        RuleFor(x => x.ClienteCode).NotEmpty().MaximumLength(5);
        RuleFor(x => x.ObraCode).NotEmpty().MaximumLength(3);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(150).WithMessage("Dirección no registrada. Verificar...");
        RuleFor(x => x.UbigeoCode).MaximumLength(6);
        RuleFor(x => x.Volume).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ElementoCode).NotEmpty().MaximumLength(2);
        RuleFor(x => x.FrequencyCode).NotEmpty().MaximumLength(2).WithMessage("Frecuencia no registrada. Verificar...");
        RuleFor(x => x.Tubes).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Supports).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CoordinatorCode).NotEmpty().MaximumLength(5).WithMessage("Coordinador no registrado. Verificar...");
        RuleFor(x => x.Observations).MaximumLength(650);
    }
}

// ---------------------------------------------------------------- CREATE

public sealed class CreateProgramacionBombaCommand : ProgramacionBombaFields, IRequest<ProgramacionBombaResponse>
{
}

public sealed class CreateProgramacionBombaCommandValidator : AbstractValidator<CreateProgramacionBombaCommand>
{
    public CreateProgramacionBombaCommandValidator() => Include(new ProgramacionBombaFieldsValidator());
}

public sealed class CreateProgramacionBombaCommandHandler
    : IRequestHandler<CreateProgramacionBombaCommand, ProgramacionBombaResponse>
{
    private readonly IUnitOfWork _uow;
    public CreateProgramacionBombaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ProgramacionBombaResponse> Handle(CreateProgramacionBombaCommand request, CancellationToken ct)
    {
        var p = new ProgramacionBomba
        {
            Code = await ProgramacionBombaRules.NextCodeAsync(_uow, ct),
            Status = EstadoProgramacion.Pendiente
        };

        await ProgramacionBombaRules.ApplyAsync(_uow, p, request, ct);
        await _uow.Facturacion.Transacciones.ProgramacionesBomba.AddAsync(p, ct);
        await ProgramacionOrdenTrabajo.SaveAsync(_uow, "la programación de bomba", ct);

        return await ProgramacionBombaRules.GetAsync(_uow, p.Code, ct);
    }
}

// ---------------------------------------------------------------- UPDATE

public sealed class UpdateProgramacionBombaCommand : IRequest<ProgramacionBombaResponse>
{
    public string Code { get; set; } = default!;
    public ProgramacionBombaFields Data { get; set; } = default!;
}

public sealed class UpdateProgramacionBombaCommandValidator : AbstractValidator<UpdateProgramacionBombaCommand>
{
    public UpdateProgramacionBombaCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(8);
        RuleFor(x => x.Data).NotNull().SetValidator(new ProgramacionBombaFieldsValidator());
    }
}

public sealed class UpdateProgramacionBombaCommandHandler
    : IRequestHandler<UpdateProgramacionBombaCommand, ProgramacionBombaResponse>
{
    private readonly IUnitOfWork _uow;
    public UpdateProgramacionBombaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ProgramacionBombaResponse> Handle(UpdateProgramacionBombaCommand request, CancellationToken ct)
    {
        var code = ProgramacionBombaRules.NormalizeCode(request.Code);

        var p = await _uow.Facturacion.Transacciones.ProgramacionesBomba.Query()
            .FirstOrDefaultAsync(x => x.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación de bomba {code} no existe.");

        if (p.Status != EstadoProgramacion.Pendiente)
        {
            throw new InvalidOperationException($"La programación de bomba {code} está {p.Status}; no se puede modificar.");
        }

        await ProgramacionBombaRules.ApplyAsync(_uow, p, request.Data, ct);
        await ProgramacionOrdenTrabajo.SaveAsync(_uow, "la programación de bomba", ct);

        return await ProgramacionBombaRules.GetAsync(_uow, code, ct);
    }
}

// ---------------------------------------------------------------- ANULAR

public sealed class AnularProgramacionBombaCommand : IRequest<ProgramacionBombaResponse>
{
    public string Code { get; set; } = default!;
}

public sealed class AnularProgramacionBombaCommandHandler
    : IRequestHandler<AnularProgramacionBombaCommand, ProgramacionBombaResponse>
{
    private readonly IUnitOfWork _uow;
    public AnularProgramacionBombaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ProgramacionBombaResponse> Handle(AnularProgramacionBombaCommand request, CancellationToken ct)
    {
        var code = ProgramacionBombaRules.NormalizeCode(request.Code);

        var p = await _uow.Facturacion.Transacciones.ProgramacionesBomba.Query()
            .FirstOrDefaultAsync(x => x.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación de bomba {code} no existe.");

        if (p.Status != EstadoProgramacion.Pendiente)
        {
            throw new InvalidOperationException($"La programación de bomba {code} está {p.Status}; solo se anula una Pendiente.");
        }

        p.Status = EstadoProgramacion.Anulada;
        await ProgramacionOrdenTrabajo.SaveAsync(_uow, "la anulación de la programación de bomba", ct);

        return await ProgramacionBombaRules.GetAsync(_uow, code, ct);
    }
}

// ---------------------------------------------------------------- GET / LISTADO

public sealed class GetProgramacionBombaByCodeQuery : IRequest<ProgramacionBombaResponse>
{
    public string Code { get; set; } = default!;
}

public sealed class GetProgramacionBombaByCodeQueryHandler
    : IRequestHandler<GetProgramacionBombaByCodeQuery, ProgramacionBombaResponse>
{
    private readonly IUnitOfWork _uow;
    public GetProgramacionBombaByCodeQueryHandler(IUnitOfWork uow) => _uow = uow;

    public Task<ProgramacionBombaResponse> Handle(GetProgramacionBombaByCodeQuery request, CancellationToken ct)
        => ProgramacionBombaRules.GetAsync(_uow, ProgramacionBombaRules.NormalizeCode(request.Code), ct);
}

/// <summary>Filtros de ges_programacion_bombas ('T' o vacío = todos). Sin filtros: las de hoy.</summary>
public sealed class GetProgramacionesBombaPaginatedQuery : PagedRequest, IRequest<PagedResult<ProgramacionBombaResponse>>
{
    public string? pro { get; set; }
    public string? cli { get; set; }
    public string? obr { get; set; }
    public string? est { get; set; }
    public DateTime? fecha_pro { get; set; }
    public DateTime? fIni { get; set; }
    public DateTime? fFin { get; set; }
}

public sealed class GetProgramacionesBombaPaginatedQueryHandler
    : IRequestHandler<GetProgramacionesBombaPaginatedQuery, PagedResult<ProgramacionBombaResponse>>
{
    private readonly IUnitOfWork _uow;
    public GetProgramacionesBombaPaginatedQueryHandler(IUnitOfWork uow) => _uow = uow;

    private static string? Filter(string? v)
    {
        var t = v?.Trim();
        return string.IsNullOrEmpty(t) || t.Equals("T", StringComparison.OrdinalIgnoreCase) ? null : t;
    }

    public async Task<PagedResult<ProgramacionBombaResponse>> Handle(GetProgramacionesBombaPaginatedQuery r, CancellationToken ct)
    {
        var query = _uow.Facturacion.Transacciones.ProgramacionesBomba.Query().AsNoTracking()
            .Include(x => x.Cliente).Include(x => x.Obra).Include(x => x.Elemento)
            .Include(x => x.Frequency).Include(x => x.Coordinator)
            .AsQueryable();

        var pro = Filter(r.pro);
        var cli = Filter(r.cli);
        var obr = Filter(r.obr);
        var est = Filter(r.est);

        if (pro is not null)
        {
            var code = ProgramacionBombaRules.NormalizeCode(pro);
            query = query.Where(x => x.Code == code);
        }
        else
        {
            if (cli is not null) { var v = OrdenTrabajoVentaRules.NormalizeFixed(cli, 5); query = query.Where(x => x.ClienteCode == v); }
            if (obr is not null) { var v = OrdenTrabajoVentaRules.NormalizeFixed(obr, 3); query = query.Where(x => x.ObraCode == v); }

            if (est is not null)
            {
                if (!int.TryParse(est, out var e) || !Enum.IsDefined(typeof(EstadoProgramacion), e))
                {
                    throw new InvalidOperationException("Estado inválido: use 01 (Pendiente) o 04 (Anulada).");
                }

                var status = (EstadoProgramacion)e;
                query = query.Where(x => x.Status == status);
            }

            if (r.fIni.HasValue && r.fFin.HasValue)
            {
                var desde = r.fIni.Value.Date;
                var hasta = r.fFin.Value.Date;
                query = query.Where(x => x.ProgramDate >= desde && x.ProgramDate <= hasta);
            }
            else if (r.fecha_pro.HasValue || (cli is null && obr is null && est is null))
            {
                var day = (r.fecha_pro ?? DateTime.Today).Date;
                query = query.Where(x => x.ProgramDate == day);
            }
        }

        var sorted = string.IsNullOrWhiteSpace(r.SortBy)
            ? query.OrderByDescending(x => x.ProgramDate).ThenByDescending(x => x.ProgramTime).ThenByDescending(x => x.Code)
            : query.ApplySort(r.SortBy, r.SortDesc ?? true);

        var paged = await sorted.ToPagedResultAsync(r.PageNumber ?? 1, r.PageSize ?? 10, ct);

        return new PagedResult<ProgramacionBombaResponse>
        {
            Items = paged.Items.Select(ProgramacionBombaRules.Map).ToList(),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }
}
