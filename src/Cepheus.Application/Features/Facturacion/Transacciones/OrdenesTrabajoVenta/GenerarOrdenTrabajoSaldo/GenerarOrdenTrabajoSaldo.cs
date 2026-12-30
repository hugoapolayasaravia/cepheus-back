using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.OrdenesTrabajoVenta.GenerarOrdenTrabajoSaldo;

/// <summary>
/// "O.T. Saldo" de la programación (PB: ue_set_ot_saldo / ue_set_btn_grb_data_detalle_saldo de w_ges_reg_ordenes_trabajo,
/// SP ges_sp_AgregaOrdenTrabajoSaldo). Crea una OT de tipo Saldo a partir de la OT de una programación:
/// copia cliente, obra, motivo, moneda y vendedor; las líneas son concreto (01) y bombeo (04) de la OT con su precio
/// y la cantidad que escribe el usuario. Las líneas de concreto dejan registro en OrdenesTrabajoVentaSaldos.
/// Regla fg_validardetalle_ot('S'): cantidad + saldo acumulado de la OT original no puede superar ControlVentas.BalanceLimit.
/// </summary>
public static class OrdenTrabajoSaldoRules
{
    public const string ConcretoTipo = "01";
    public const string BombeoTipo = "04";

    public static bool IsSaldoTipo(string tipo) => tipo is ConcretoTipo or BombeoTipo;

    public static async Task<decimal> GetAcumuladoAsync(IUnitOfWork uow, string originCode, CancellationToken ct)
        => await uow.Facturacion.Transacciones.OrdenesTrabajoVentaSaldos
               .Query().AsNoTracking()
               .Where(s => s.OriginCode == originCode)
               .Select(s => (decimal?)s.Quantity)
               .SumAsync(ct) ?? 0m;

    public static async Task<decimal?> GetTopeAsync(IUnitOfWork uow, CancellationToken ct)
        => await uow.Comunes.ControlesVentas
               .Query().AsNoTracking()
               .Select(x => (int?)x.BalanceLimit)
               .FirstOrDefaultAsync(ct);
}

// ---------------------------------------------------------------- INFO (datos para abrir la pantalla)

public sealed class SaldoLineaResponse
{
    public string ProductoTipoCode { get; set; } = default!;
    public string ProductoCode { get; set; } = default!;
    public string ProductoName { get; set; } = default!;
    public string NegocioCode { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public decimal OtQuantity { get; set; }
}

public sealed class OrdenTrabajoSaldoInfoResponse
{
    public string ProgramacionCode { get; set; } = default!;
    public string OrdenTrabajoCode { get; set; } = default!;
    /// <summary>OT original sobre la que se acumula el saldo (pedido_origen, o la propia OT).</summary>
    public string OriginCode { get; set; } = default!;
    public string ClienteCode { get; set; } = default!;
    public string ObraCode { get; set; } = default!;
    /// <summary>Saldo acumulado de la OT original (suma de Saldos.cantidad_sal).</summary>
    public decimal SaldoAcumulado { get; set; }
    /// <summary>TOPE_SALDO (null = sin tope configurado).</summary>
    public decimal? Tope { get; set; }
    public List<SaldoLineaResponse> Lineas { get; set; } = new();
}

public sealed class GetOrdenTrabajoSaldoInfoQuery : IRequest<OrdenTrabajoSaldoInfoResponse>
{
    public string ProgramacionCode { get; set; } = default!;
}

public sealed class GetOrdenTrabajoSaldoInfoQueryHandler
    : IRequestHandler<GetOrdenTrabajoSaldoInfoQuery, OrdenTrabajoSaldoInfoResponse>
{
    private readonly IUnitOfWork _uow;
    public GetOrdenTrabajoSaldoInfoQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<OrdenTrabajoSaldoInfoResponse> Handle(GetOrdenTrabajoSaldoInfoQuery request, CancellationToken ct)
    {
        var (prog, ot) = await SaldoLoader.LoadAsync(_uow, request.ProgramacionCode, ct);
        var origin = ot.OriginCode ?? ot.Code;

        var lines = await _uow.Facturacion.Transacciones.OrdenesTrabajoVentaDetalle
            .Query().AsNoTracking()
            .Where(d => d.OrdenTrabajoCode == ot.Code
                        && d.Status != EstadoDetalleOrdenTrabajoVenta.Anulado
                        && (d.ProductoTipoCode == OrdenTrabajoSaldoRules.ConcretoTipo
                            || d.ProductoTipoCode == OrdenTrabajoSaldoRules.BombeoTipo))
            .OrderBy(d => d.Item)
            .Select(d => new SaldoLineaResponse
            {
                ProductoTipoCode = d.ProductoTipoCode,
                ProductoCode = d.ProductoCode,
                ProductoName = d.Producto.Name,
                NegocioCode = d.NegocioCode,
                UnitPrice = Math.Abs(d.UnitPrice),
                OtQuantity = d.Quantity
            })
            .ToListAsync(ct);

        return new OrdenTrabajoSaldoInfoResponse
        {
            ProgramacionCode = prog.Code,
            OrdenTrabajoCode = ot.Code,
            OriginCode = origin,
            ClienteCode = ot.ClienteCode,
            ObraCode = ot.ObraCode,
            SaldoAcumulado = await OrdenTrabajoSaldoRules.GetAcumuladoAsync(_uow, origin, ct),
            Tope = await OrdenTrabajoSaldoRules.GetTopeAsync(_uow, ct),
            Lineas = lines
        };
    }
}

internal static class SaldoLoader
{
    public static async Task<(ProgramacionConcreto Prog, OrdenTrabajoVenta Ot)> LoadAsync(
        IUnitOfWork uow, string programacionCode, CancellationToken ct)
    {
        var code = programacionCode.Trim().PadLeft(8, '0');

        var prog = await uow.Facturacion.Transacciones.ProgramacionesConcreto
            .Query().AsNoTracking()
            .FirstOrDefaultAsync(p => p.Code == code, ct)
            ?? throw new KeyNotFoundException($"La programación {code} no existe.");

        if (prog.Status == EstadoProgramacion.Anulada)
        {
            throw new InvalidOperationException($"La programación {code} está anulada.");
        }

        var ot = await uow.Facturacion.Transacciones.OrdenesTrabajoVenta
            .Query().AsNoTracking()
            .FirstOrDefaultAsync(o => o.Code == prog.OrdenTrabajoCode, ct)
            ?? throw new KeyNotFoundException($"La Orden de Trabajo {prog.OrdenTrabajoCode} no existe.");

        return (prog, ot);
    }
}

// ---------------------------------------------------------------- GENERAR

public sealed class SaldoLineaRequest
{
    public string ProductoTipoCode { get; set; } = default!;
    public string ProductoCode { get; set; } = default!;
    public decimal Quantity { get; set; }
}

public sealed class GenerarOrdenTrabajoSaldoCommand : IRequest<OrdenTrabajoVentaResponse>
{
    public string ProgramacionCode { get; set; } = default!;
    public List<SaldoLineaRequest> Lineas { get; set; } = new();
}

public sealed class GenerarOrdenTrabajoSaldoCommandValidator : AbstractValidator<GenerarOrdenTrabajoSaldoCommand>
{
    public GenerarOrdenTrabajoSaldoCommandValidator()
    {
        RuleFor(x => x.ProgramacionCode).NotEmpty().MaximumLength(8);
        RuleFor(x => x.Lineas).NotEmpty().WithMessage("No existe detalle. Reintente.");
        RuleForEach(x => x.Lineas).ChildRules(l =>
        {
            l.RuleFor(x => x.ProductoTipoCode).NotEmpty().MaximumLength(2);
            l.RuleFor(x => x.ProductoCode).NotEmpty().MaximumLength(4);
            l.RuleFor(x => x.Quantity).GreaterThan(0m).WithMessage("Cantidad no registrada o no puede ser negativa.");
        });
    }
}

public sealed class GenerarOrdenTrabajoSaldoCommandHandler
    : IRequestHandler<GenerarOrdenTrabajoSaldoCommand, OrdenTrabajoVentaResponse>
{
    private readonly IUnitOfWork _uow;
    public GenerarOrdenTrabajoSaldoCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<OrdenTrabajoVentaResponse> Handle(GenerarOrdenTrabajoSaldoCommand request, CancellationToken ct)
    {
        var (prog, src) = await SaldoLoader.LoadAsync(_uow, request.ProgramacionCode, ct);
        var origin = src.OriginCode ?? src.Code;

        if (src.Stage == EtapaOrdenTrabajoVenta.Anulada || src.Status != EstadoOrdenTrabajoVenta.Activo)
        {
            throw new InvalidOperationException($"La Orden de Trabajo {src.Code} no está activa.");
        }

        var srcLines = await _uow.Facturacion.Transacciones.OrdenesTrabajoVentaDetalle
            .Query().AsNoTracking()
            .Where(d => d.OrdenTrabajoCode == src.Code && d.Status != EstadoDetalleOrdenTrabajoVenta.Anulado)
            .ToListAsync(ct);

        var acumulado = await OrdenTrabajoSaldoRules.GetAcumuladoAsync(_uow, origin, ct);
        var tope = await OrdenTrabajoSaldoRules.GetTopeAsync(_uow, ct);

        var obra = await OrdenTrabajoVentaCabecera.GetObraAsync(_uow, src.ClienteCode, src.ObraCode, ct);

        var ot = new OrdenTrabajoVenta
        {
            ClienteCode = src.ClienteCode,
            ObraCode = src.ObraCode,
            Type = TipoOrdenTrabajoVenta.Saldo,
            Stage = EtapaOrdenTrabajoVenta.Pendiente,
            Status = EstadoOrdenTrabajoVenta.Activo,
            IsModifiable = true,
            PassedToProduction = false,
            CreditObservations = string.Empty,
            OriginCode = origin,
            Total = 0m
        };

        var time = OrdenTrabajoVentaRules.IsValidTime(prog.ProgramTime) ? prog.ProgramTime : src.DispatchTime;

        await OrdenTrabajoVentaCabecera.ApplyAsync(_uow, ot, new OrdenTrabajoVentaUpdateFields
        {
            DispatchDate = prog.ProgramDate.Date,
            DispatchTime = time,
            VendedorCode = src.VendedorCode,
            MotivoCode = src.MotivoCode,
            CurrencyCode = src.CurrencyCode,
            Observations = $"OT POR SALDO DE {src.Code}",
            PurchaseOrderNumber = src.PurchaseOrderNumber
        }, obra, null, ct);

        ot.Code = await OrdenTrabajoVentaRules.NextCodeAsync(_uow, ct);

        var saldos = new List<OrdenTrabajoVentaSaldo>();

        foreach (var r in request.Lineas)
        {
            var tipo = OrdenTrabajoVentaLineas.NormalizeTipo(r.ProductoTipoCode);
            var producto = OrdenTrabajoVentaLineas.NormalizeProducto(r.ProductoCode);

            if (!OrdenTrabajoSaldoRules.IsSaldoTipo(tipo))
            {
                throw new InvalidOperationException("La OT de saldo solo admite concreto (01) y bombeo (04).");
            }

            var from = srcLines.FirstOrDefault(d => d.ProductoTipoCode == tipo && d.ProductoCode == producto)
                ?? throw new InvalidOperationException($"El producto {tipo}/{producto} no está en la OT {src.Code}.");

            if (r.Quantity <= 0m)
            {
                throw new InvalidOperationException("Cantidad no registrada o no puede ser negativa. Verificar...");
            }

            if (tope.HasValue && r.Quantity + acumulado > tope.Value)
            {
                throw new InvalidOperationException(FormattableString.Invariant(
                    $"Cantidad no puede ser mayor al permitido (tope {tope.Value:0.##}, saldo acumulado {acumulado:0.##}). Verificar..."));
            }

            if (ot.Detalles.Any(d => d.ProductoTipoCode == tipo && d.ProductoCode == producto))
            {
                throw new InvalidOperationException($"El producto {tipo}/{producto} está repetido.");
            }

            var price = Math.Abs(from.UnitPrice);
            var signed = OrdenTrabajoVentaRules.SignedPrice(tipo, price);

            ot.Detalles.Add(new OrdenTrabajoVentaDetalle
            {
                OrdenTrabajoCode = ot.Code,
                ProductoTipoCode = tipo,
                ProductoCode = producto,
                NegocioCode = from.NegocioCode,
                Quantity = r.Quantity,
                UnitPrice = signed,
                Total = OrdenTrabajoVentaRules.LineTotal(r.Quantity, signed),
                Status = EstadoDetalleOrdenTrabajoVenta.Pendiente
            });

            if (tipo == OrdenTrabajoSaldoRules.ConcretoTipo)
            {
                saldos.Add(new OrdenTrabajoVentaSaldo
                {
                    OriginCode = origin,
                    SaldoOrdenTrabajoCode = ot.Code,
                    ProgramacionCode = prog.Code,
                    ProductoTipoCode = tipo,
                    ProductoCode = producto,
                    Quantity = r.Quantity
                });
            }
        }

        OrdenTrabajoVentaRules.Recalculate(ot);

        await _uow.Facturacion.Transacciones.OrdenesTrabajoVenta.AddAsync(ot, ct);

        foreach (var s in saldos)
        {
            await _uow.Facturacion.Transacciones.OrdenesTrabajoVentaSaldos.AddAsync(s, ct);
        }

        await OrdenTrabajoVentaReader.SaveAsync(_uow, ct);

        return await OrdenTrabajoVentaReader.GetAsync(_uow, ot.Code, ct);
    }
}
