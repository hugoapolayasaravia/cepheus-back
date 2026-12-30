using Cepheus.Application.Comun.Extensions;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.Programaciones.Common;
using Cepheus.Application.Features.Facturacion.Transacciones.ProgramacionesConcreto.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.GuiasTiempos;

/// <summary>Tiempos de una guía de concreto (PB: w_ges_bus_programacion_ot_guia).</summary>
public sealed class GuiaTiemposResponse
{
    public string GuiaNumber { get; set; } = default!;
    public DateTime IssueDate { get; set; }
    public string? DispatchTime { get; set; }
    public string? VehicleCode { get; set; }
    public EstadoGuiaRemisionVenta GuiaStatus { get; set; }
    public string? ProgramacionCode { get; set; }
    public string? OrdenTrabajoCode { get; set; }
    public string ClienteCode { get; set; } = default!;
    public string? ClienteName { get; set; }
    public string ObraCode { get; set; } = default!;
    public string? ObraName { get; set; }
    public string PlantCode { get; set; } = default!;
    public decimal Quantity { get; set; }

    /// <summary>M, T o N. Si aún no hay tiempos se sugiere según la hora de despacho de la guía.</summary>
    public string Turn { get; set; } = default!;
    public bool HasTiempos { get; set; }

    public string? PlantDeparture { get; set; }
    public string? WorkArrival { get; set; }
    public string? PourStart { get; set; }
    public string? PourEnd { get; set; }
    public string? WorkDeparture { get; set; }
    public string? PlantArrival { get; set; }
    public string? Observations { get; set; }
    public string? ReferenceGuiaNumber { get; set; }

    /// <summary>Avisos no bloqueantes (el legacy graba "bajo su responsabilidad").</summary>
    public List<string> Warnings { get; set; } = new();
}

public static class GuiaTiemposReader
{
    public static string SuggestTurn(string? dispatchTime)
    {
        if (dispatchTime is not null && TimeOnly.TryParse(dispatchTime, out var t))
        {
            if (t >= new TimeOnly(5, 0) && t <= new TimeOnly(13, 0)) return "M";
            if (t > new TimeOnly(13, 0) && t <= new TimeOnly(23, 0)) return "T";
        }

        return "N";
    }

    public static async Task<GuiaTiemposResponse> GetAsync(IUnitOfWork uow, string number, CancellationToken ct)
    {
        var g = await uow.Facturacion.Transacciones.GuiasRemisionVenta.Query().AsNoTracking()
            .Include(x => x.Cliente)
            .Include(x => x.Obra)
            .Include(x => x.Detalles)
            .FirstOrDefaultAsync(x => x.Number == number, ct)
            ?? throw new KeyNotFoundException($"La guía {number} no existe.");

        var t = await uow.Facturacion.Transacciones.GuiasRemisionVentaTiempos.Query().AsNoTracking()
            .FirstOrDefaultAsync(x => x.GuiaNumber == number, ct);

        var r = new GuiaTiemposResponse
        {
            GuiaNumber = g.Number,
            IssueDate = g.IssueDate,
            DispatchTime = g.DispatchTime,
            VehicleCode = g.VehicleCode,
            GuiaStatus = g.Status,
            ProgramacionCode = g.ProgramacionCode,
            OrdenTrabajoCode = g.OrdenTrabajoCode,
            ClienteCode = g.ClienteCode,
            ClienteName = g.Cliente?.Name,
            ObraCode = g.ObraCode,
            ObraName = g.Obra?.Description,
            PlantCode = g.PlantCode,
            Quantity = g.Detalles.Where(d => d.ProductoTipoCode == "01").Sum(d => d.Quantity),
            HasTiempos = t is not null,
            Turn = t is null ? SuggestTurn(g.DispatchTime) : TiemposRules.TurnoCode(t.Turn)
        };

        if (t is not null)
        {
            r.PlantDeparture = TiemposRules.Format(t.PlantDeparture);
            r.WorkArrival = TiemposRules.Format(t.WorkArrival);
            r.PourStart = TiemposRules.Format(t.PourStart);
            r.PourEnd = TiemposRules.Format(t.PourEnd);
            r.WorkDeparture = TiemposRules.Format(t.WorkDeparture);
            r.PlantArrival = TiemposRules.Format(t.PlantArrival);
            r.Observations = t.Observations;
            r.ReferenceGuiaNumber = t.ReferenceGuiaNumber;
            r.Warnings = TiemposRules.Warnings(t.PlantDeparture, t.WorkArrival, t.PourStart, t.PourEnd, t.WorkDeparture, t.PlantArrival);
        }

        return r;
    }
}

// ---------------------------------------------------------------- GET

public sealed class GetGuiaTiemposQuery : IRequest<GuiaTiemposResponse>
{
    public string Number { get; set; } = default!;
}

public sealed class GetGuiaTiemposQueryHandler : IRequestHandler<GetGuiaTiemposQuery, GuiaTiemposResponse>
{
    private readonly IUnitOfWork _uow;
    public GetGuiaTiemposQueryHandler(IUnitOfWork uow) => _uow = uow;

    public Task<GuiaTiemposResponse> Handle(GetGuiaTiemposQuery request, CancellationToken ct)
        => GuiaTiemposReader.GetAsync(_uow, request.Number.Trim(), ct);
}

// ---------------------------------------------------------------- SAVE

public class GuiaTiemposFields
{
    /// <summary>Turno M, T o N (obligatorio: "Seleccione un turno...").</summary>
    public string Turn { get; set; } = default!;

    public string? PlantDeparture { get; set; }
    public string? WorkArrival { get; set; }
    public string? PourStart { get; set; }
    public string? PourEnd { get; set; }
    public string? WorkDeparture { get; set; }
    public string? PlantArrival { get; set; }
    public string? Observations { get; set; }

    /// <summary>Guía de referencia: si viene, los 6 tiempos se guardan sin dato (como el legacy).</summary>
    public string? ReferenceGuiaNumber { get; set; }
}

public sealed class SaveGuiaTiemposCommand : IRequest<GuiaTiemposResponse>
{
    public string Number { get; set; } = default!;
    public GuiaTiemposFields Data { get; set; } = default!;
}

public sealed class SaveGuiaTiemposCommandValidator : AbstractValidator<SaveGuiaTiemposCommand>
{
    public SaveGuiaTiemposCommandValidator()
    {
        RuleFor(x => x.Number).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Data).NotNull();
        When(x => x.Data is not null, () =>
        {
            RuleFor(x => x.Data.Turn).NotEmpty().WithMessage("Seleccione un turno...");
            RuleFor(x => x.Data.Observations).MaximumLength(100);
            RuleFor(x => x.Data.ReferenceGuiaNumber).MaximumLength(10);
        });
    }
}

public sealed class SaveGuiaTiemposCommandHandler : IRequestHandler<SaveGuiaTiemposCommand, GuiaTiemposResponse>
{
    private readonly IUnitOfWork _uow;
    public SaveGuiaTiemposCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<GuiaTiemposResponse> Handle(SaveGuiaTiemposCommand request, CancellationToken ct)
    {
        var number = request.Number.Trim();
        var d = request.Data;

        var guia = await _uow.Facturacion.Transacciones.GuiasRemisionVenta.Query().AsNoTracking()
            .Select(g => new { g.Number, g.Status })
            .FirstOrDefaultAsync(g => g.Number == number, ct)
            ?? throw new KeyNotFoundException($"La guía {number} no existe.");

        if (guia.Status == EstadoGuiaRemisionVenta.Anulado)
        {
            throw new InvalidOperationException($"La guía {number} está anulada: no se registran tiempos.");
        }

        var turn = TiemposRules.ParseTurno(d.Turn);

        var reference = string.IsNullOrWhiteSpace(d.ReferenceGuiaNumber) ? null : d.ReferenceGuiaNumber.Trim();

        if (reference is not null && reference == number)
        {
            throw new InvalidOperationException("La guía de referencia no puede ser la misma guía.");
        }

        TimeOnly? salPla = null, lleObr = null, ini = null, fin = null, salObr = null, llePla = null;

        if (reference is null)
        {
            salPla = TiemposRules.ParseHora(d.PlantDeparture, "Salida de Planta");
            lleObr = TiemposRules.ParseHora(d.WorkArrival, "Llegada a Obra");
            ini = TiemposRules.ParseHora(d.PourStart, "Inicio de Vaceado");
            fin = TiemposRules.ParseHora(d.PourEnd, "Fin de Vaceado");
            salObr = TiemposRules.ParseHora(d.WorkDeparture, "Salida de Obra");
            llePla = TiemposRules.ParseHora(d.PlantArrival, "Llegada a Planta");
        }

        var row = await _uow.Facturacion.Transacciones.GuiasRemisionVentaTiempos.Query()
            .FirstOrDefaultAsync(x => x.GuiaNumber == number, ct);

        if (row is null)
        {
            row = new GuiaRemisionVentaTiempos { GuiaNumber = number };
            await _uow.Facturacion.Transacciones.GuiasRemisionVentaTiempos.AddAsync(row, ct);
        }

        row.Turn = turn;
        row.PlantDeparture = salPla;
        row.WorkArrival = lleObr;
        row.PourStart = ini;
        row.PourEnd = fin;
        row.WorkDeparture = salObr;
        row.PlantArrival = llePla;
        row.Observations = OrdenTrabajoVentaRules.NormalizeText(d.Observations);
        row.ReferenceGuiaNumber = reference;

        await ProgramacionOrdenTrabajo.SaveAsync(_uow, "los tiempos de la guía", ct);

        return await GuiaTiemposReader.GetAsync(_uow, number, ct);
    }
}

// ---------------------------------------------------------------- LISTADO

/// <summary>
/// Réplica de ges_programacion_de_ot_guias_horas_despachos: guías de concreto con sus tiempos, filtradas por los datos
/// de la programación ('T' o vacío = todos). Sin filtros se listan las programaciones de hoy.
/// </summary>
public sealed class GetGuiasTiemposPaginatedQuery : PagedRequest, IRequest<PagedResult<GuiaTiemposListadoResponse>>
{
    public string? pro { get; set; }
    public string? ord { get; set; }
    public string? cli { get; set; }
    public string? obr { get; set; }
    public string? ven { get; set; }
    public string? pla { get; set; }
    public string? est { get; set; }
    public DateTime? fecha_pro { get; set; }
    public DateTime? fIni { get; set; }
    public DateTime? fFin { get; set; }
}

public sealed class GuiaTiemposListadoResponse
{
    public string GuiaNumber { get; set; } = default!;
    public string? VehicleCode { get; set; }
    public string? DispatchTime { get; set; }
    public string ProgramacionCode { get; set; } = default!;
    public DateTime ProgramDate { get; set; }
    public string ProgramTime { get; set; } = default!;
    public string OrdenTrabajoCode { get; set; } = default!;
    public string? ClienteName { get; set; }
    public string? ObraName { get; set; }
    public string PlantCode { get; set; } = default!;
    public decimal Quantity { get; set; }
    public EstadoGuiaRemisionVenta GuiaStatus { get; set; }
    public string? Turn { get; set; }
    public string? PlantDeparture { get; set; }
    public string? WorkArrival { get; set; }
    public string? PourStart { get; set; }
    public string? PourEnd { get; set; }
    public string? WorkDeparture { get; set; }
    public string? PlantArrival { get; set; }
    public string? Observations { get; set; }
    public string? ReferenceGuiaNumber { get; set; }
}

public sealed class GetGuiasTiemposPaginatedQueryHandler
    : IRequestHandler<GetGuiasTiemposPaginatedQuery, PagedResult<GuiaTiemposListadoResponse>>
{
    private readonly IUnitOfWork _uow;
    public GetGuiasTiemposPaginatedQueryHandler(IUnitOfWork uow) => _uow = uow;

    private static string? Filter(string? v)
    {
        var t = v?.Trim();
        return string.IsNullOrEmpty(t) || t.Equals("T", StringComparison.OrdinalIgnoreCase) ? null : t;
    }

    public async Task<PagedResult<GuiaTiemposListadoResponse>> Handle(GetGuiasTiemposPaginatedQuery r, CancellationToken ct)
    {
        var progs = _uow.Facturacion.Transacciones.ProgramacionesConcreto.Query().AsNoTracking();

        var pro = Filter(r.pro);
        var ord = Filter(r.ord);
        var cli = Filter(r.cli);
        var obr = Filter(r.obr);
        var ven = Filter(r.ven);
        var pla = Filter(r.pla);
        var est = Filter(r.est);

        if (pro is not null)
        {
            var code = ProgramacionConcretoRules.NormalizeCode(pro);
            progs = progs.Where(x => x.Code == code);
        }
        else
        {
            if (ord is not null) { var v = ProgramacionOrdenTrabajo.NormalizeCode(ord); progs = progs.Where(x => x.OrdenTrabajoCode == v); }
            if (cli is not null) { var v = OrdenTrabajoVentaRules.NormalizeFixed(cli, 5); progs = progs.Where(x => x.OrdenTrabajo.ClienteCode == v); }
            if (obr is not null) { var v = OrdenTrabajoVentaRules.NormalizeFixed(obr, 3); progs = progs.Where(x => x.OrdenTrabajo.ObraCode == v); }
            if (ven is not null) { var v = OrdenTrabajoVentaRules.NormalizeFixed(ven, 4); progs = progs.Where(x => x.OrdenTrabajo.VendedorCode == v); }
            if (pla is not null) { var v = OrdenTrabajoVentaRules.NormalizeFixed(pla, 2); progs = progs.Where(x => x.PlantCode == v); }

            if (est is not null)
            {
                if (!int.TryParse(est, out var e) || !Enum.IsDefined(typeof(EstadoProgramacion), e))
                {
                    throw new InvalidOperationException("Estado inválido: use 01 (Pendiente), 04 (Anulada) o 11 (Cerrada).");
                }

                var status = (EstadoProgramacion)e;
                progs = progs.Where(x => x.Status == status);
            }

            if (r.fIni.HasValue && r.fFin.HasValue)
            {
                var desde = r.fIni.Value.Date;
                var hasta = r.fFin.Value.Date;
                progs = progs.Where(x => x.ProgramDate >= desde && x.ProgramDate <= hasta);
            }
            else
            {
                var hasOther = ord is not null || cli is not null || obr is not null || ven is not null
                               || pla is not null || est is not null;

                if (r.fecha_pro.HasValue || !hasOther)
                {
                    var day = (r.fecha_pro ?? DateTime.Today).Date;
                    progs = progs.Where(x => x.ProgramDate == day);
                }
            }
        }

        var query =
            from g in _uow.Facturacion.Transacciones.GuiasRemisionVenta.Query().AsNoTracking()
            join p in progs on g.ProgramacionCode equals p.Code
            where g.ProgramacionType == TipoProgramacionGuia.Concreto
            join t0 in _uow.Facturacion.Transacciones.GuiasRemisionVentaTiempos.Query().AsNoTracking()
                on g.Number equals t0.GuiaNumber into tj
            from t in tj.DefaultIfEmpty()
            orderby p.ProgramDate descending, p.ProgramTime descending, g.Number descending
            select new Row
            {
                GuiaNumber = g.Number,
                VehicleCode = g.VehicleCode,
                DispatchTime = g.DispatchTime,
                ProgramacionCode = p.Code,
                ProgramDate = p.ProgramDate,
                ProgramTime = p.ProgramTime,
                OrdenTrabajoCode = p.OrdenTrabajoCode,
                ClienteName = g.Cliente.Name,
                ObraName = g.Obra.Description,
                PlantCode = g.PlantCode,
                Quantity = g.Detalles.Where(d => d.ProductoTipoCode == "01").Sum(d => d.Quantity),
                GuiaStatus = g.Status,
                HasTiempos = t != null,
                Turn = t == null ? TurnoDespacho.Manana : t.Turn,
                PlantDeparture = t == null ? null : t.PlantDeparture,
                WorkArrival = t == null ? null : t.WorkArrival,
                PourStart = t == null ? null : t.PourStart,
                PourEnd = t == null ? null : t.PourEnd,
                WorkDeparture = t == null ? null : t.WorkDeparture,
                PlantArrival = t == null ? null : t.PlantArrival,
                Observations = t == null ? null : t.Observations,
                ReferenceGuiaNumber = t == null ? null : t.ReferenceGuiaNumber
            };

        var paged = await query.ToPagedResultAsync(r.PageNumber ?? 1, r.PageSize ?? 10, ct);

        return new PagedResult<GuiaTiemposListadoResponse>
        {
            Items = paged.Items.Select(x => new GuiaTiemposListadoResponse
            {
                GuiaNumber = x.GuiaNumber,
                VehicleCode = x.VehicleCode,
                DispatchTime = x.DispatchTime,
                ProgramacionCode = x.ProgramacionCode,
                ProgramDate = x.ProgramDate,
                ProgramTime = x.ProgramTime,
                OrdenTrabajoCode = x.OrdenTrabajoCode,
                ClienteName = x.ClienteName,
                ObraName = x.ObraName,
                PlantCode = x.PlantCode,
                Quantity = x.Quantity,
                GuiaStatus = x.GuiaStatus,
                Turn = x.HasTiempos ? TiemposRules.TurnoCode(x.Turn) : null,
                PlantDeparture = TiemposRules.Format(x.PlantDeparture),
                WorkArrival = TiemposRules.Format(x.WorkArrival),
                PourStart = TiemposRules.Format(x.PourStart),
                PourEnd = TiemposRules.Format(x.PourEnd),
                WorkDeparture = TiemposRules.Format(x.WorkDeparture),
                PlantArrival = TiemposRules.Format(x.PlantArrival),
                Observations = x.Observations,
                ReferenceGuiaNumber = x.ReferenceGuiaNumber
            }).ToList(),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    private sealed class Row
    {
        public string GuiaNumber { get; set; } = default!;
        public string? VehicleCode { get; set; }
        public string? DispatchTime { get; set; }
        public string ProgramacionCode { get; set; } = default!;
        public DateTime ProgramDate { get; set; }
        public string ProgramTime { get; set; } = default!;
        public string OrdenTrabajoCode { get; set; } = default!;
        public string? ClienteName { get; set; }
        public string? ObraName { get; set; }
        public string PlantCode { get; set; } = default!;
        public decimal Quantity { get; set; }
        public EstadoGuiaRemisionVenta GuiaStatus { get; set; }
        public bool HasTiempos { get; set; }
        public TurnoDespacho Turn { get; set; }
        public TimeOnly? PlantDeparture { get; set; }
        public TimeOnly? WorkArrival { get; set; }
        public TimeOnly? PourStart { get; set; }
        public TimeOnly? PourEnd { get; set; }
        public TimeOnly? WorkDeparture { get; set; }
        public TimeOnly? PlantArrival { get; set; }
        public string? Observations { get; set; }
        public string? ReferenceGuiaNumber { get; set; }
    }
}
