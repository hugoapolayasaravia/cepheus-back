using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.AsientosContables.Common;
using Cepheus.Domain.Contabilidad.Transacciones;
using Cepheus.Domain.Rrhh.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Rrhh.Transacciones.AsientoPlanilla
{
    public record GetAsientoPlanillaQuery(int Year, string WeekCode, string TipoTrabajadorCode)
        : IRequest<AsientoPlanillaResponse>;

    public record GenerarAsientoPlanillaCommand(int Year, string WeekCode, string TipoTrabajadorCode)
        : IRequest<AsientoPlanillaResponse>;

    public record AnularAsientoPlanillaCommand(int Year, string WeekCode, string TipoTrabajadorCode) : IRequest<Unit>;

    public record AsientoPlanillaLinea(
        int Item, string PlantaCode, string CuentaCode, string CuentaNombre, string? AnexoTipoCode, string? AnexoCode,
        decimal Cargo, decimal Abono, bool EsDestino);

    public record AsientoPlanillaResponse(
        string? AsientoCodigo,      // informado si el asiento ya está generado
        bool SemanaCerrada,
        string? Descripcion,
        DateTime? Fecha,
        decimal TipoCambio,
        int Personas,
        decimal TotalCargos,
        decimal TotalAbonos,
        List<AsientoPlanillaLinea> Lineas,
        List<string> Errores);

    internal static class AsientoPlanillaComun
    {
        public static Task<PlanillaCierre?> CierreAsync(
            IUnitOfWork uow, int year, string weekCode, string tipo, CancellationToken ct)
        {
            var week = weekCode.Trim();
            var t = tipo.Trim().ToUpperInvariant();
            return uow.Rrhh.Transacciones.PlanillaCierres.Query()
                .FirstOrDefaultAsync(c => c.Year == year && c.WeekCode == week && c.TipoTrabajadorCode == t, ct);
        }

        public static AsientoPlanillaResponse Respuesta(
            AsientoContable? asiento, string? codigo, bool cerrada, int personas,
            IReadOnlyDictionary<string, string> nombres, List<string> errores)
            => new(
                codigo,
                cerrada,
                asiento?.Descripcion,
                asiento?.FechaProceso,
                asiento?.TipoCambio ?? 0m,
                personas,
                asiento?.TotalCargosSol ?? 0m,
                asiento?.TotalAbonosSol ?? 0m,
                (asiento?.Detalles ?? Enumerable.Empty<AsientoContableDetalle>())
                    .OrderBy(d => d.ItemNumber)
                    .Select(d => new AsientoPlanillaLinea(
                        d.ItemNumber, d.PlantaCode, d.CuentaContableCode,
                        nombres.TryGetValue(d.CuentaContableCode.Trim(), out var n) ? n : string.Empty,
                        d.AnexoTipoCode, d.AnexoCode, d.CargoSol, d.AbonoSol, d.EsDestino))
                    .ToList(),
                errores);
    }

    /// <summary>Muestra el asiento ya generado o, si no existe, la vista previa con sus observaciones.</summary>
    public class GetAsientoPlanillaQueryHandler : IRequestHandler<GetAsientoPlanillaQuery, AsientoPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetAsientoPlanillaQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<AsientoPlanillaResponse> Handle(GetAsientoPlanillaQuery request, CancellationToken cancellationToken)
        {
            var cierre = await AsientoPlanillaComun.CierreAsync(
                _uow, request.Year, request.WeekCode, request.TipoTrabajadorCode, cancellationToken);
            var codigo = cierre?.AsientoContable?.Trim();

            if (!string.IsNullOrEmpty(codigo))
            {
                var (anio, mes, tipo, numero) = AsientoContableRules.ParseCodigo(codigo);
                var asiento = await _uow.Contabilidad.Transacciones.AsientosContables.Query().AsNoTracking()
                    .Include(a => a.Detalles)
                    .FirstOrDefaultAsync(
                        a => a.Anio == anio && a.Mes == mes && a.TipoAsientoCode == tipo && a.Numero == numero,
                        cancellationToken)
                    ?? throw new KeyNotFoundException($"Asiento {codigo} no encontrado.");

                var cuentas = asiento.Detalles.Select(d => d.CuentaContableCode).Distinct().ToList();
                var nombres = (await _uow.Contabilidad.Maestros.CuentasContables.Query().AsNoTracking()
                        .Where(c => cuentas.Contains(c.Code)).ToListAsync(cancellationToken))
                    .ToDictionary(c => c.Code.Trim(), c => c.Name);

                var personas = await _uow.Rrhh.Transacciones.PlanillasTrabajador.Query()
                    .CountAsync(p => p.Year == cierre!.Year && p.WeekCode == cierre.WeekCode
                                     && p.TipoTrabajadorCode == cierre.TipoTrabajadorCode, cancellationToken);

                return AsientoPlanillaComun.Respuesta(asiento, codigo, true, personas, nombres, new List<string>());
            }

            var armado = await AsientoPlanillaBuilder.BuildAsync(
                _uow, request.Year, request.WeekCode, request.TipoTrabajadorCode, "00000", cancellationToken);

            return AsientoPlanillaComun.Respuesta(
                armado.Asiento, null, cierre is not null, armado.Personas, armado.NombresCuenta, armado.Errores);
        }
    }

    /// <summary>Genera el asiento de una semana cerrada, en una sola transacción.</summary>
    public class GenerarAsientoPlanillaCommandHandler
        : IRequestHandler<GenerarAsientoPlanillaCommand, AsientoPlanillaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GenerarAsientoPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<AsientoPlanillaResponse> Handle(GenerarAsientoPlanillaCommand request, CancellationToken cancellationToken)
            => _uow.ExecuteInTransactionAsync(
                token => GenerarAsync(request, token),
                IsolationLevel.ReadCommitted,
                cancellationToken);

        private async Task<AsientoPlanillaResponse> GenerarAsync(GenerarAsientoPlanillaCommand request, CancellationToken ct)
        {
            await _uow.AcquireAppLockAsync(
                $"asiento-planilla:{request.Year}{request.WeekCode.Trim()}{request.TipoTrabajadorCode.Trim()}", 15000, ct);

            var cierre = await AsientoPlanillaComun.CierreAsync(
                _uow, request.Year, request.WeekCode, request.TipoTrabajadorCode, ct)
                ?? throw new InvalidOperationException("Cierre la planilla del periodo antes de generar su asiento contable.");

            if (!string.IsNullOrWhiteSpace(cierre.AsientoContable))
            {
                throw new InvalidOperationException($"El periodo ya tiene el asiento {cierre.AsientoContable.Trim()}.");
            }

            // Primera pasada para conocer el período y el tipo de asiento (y validar); la segunda lleva el número.
            var previa = await AsientoPlanillaBuilder.BuildAsync(
                _uow, request.Year, request.WeekCode, request.TipoTrabajadorCode, "00000", ct);
            Exigir(previa);

            var (anio, mes, tipo) = (previa.Asiento!.Anio, previa.Asiento.Mes, previa.Asiento.TipoAsientoCode);
            await _uow.AcquireAppLockAsync(AsientoNumeroGenerator.LockResource(anio, mes, tipo), 15000, ct);
            var numero = await AsientoNumeroGenerator.NextAsync(_uow, anio, mes, tipo, ct);

            var armado = await AsientoPlanillaBuilder.BuildAsync(
                _uow, request.Year, request.WeekCode, request.TipoTrabajadorCode, numero, ct);
            Exigir(armado);
            var asiento = armado.Asiento!;
            AsientoCuadre.EnsureBalanced(asiento);

            await _uow.Contabilidad.Transacciones.AsientosContables.AddAsync(asiento, ct);
            cierre.AsientoContable = asiento.Codigo;
            await _uow.SaveChangesAsync(ct);

            return AsientoPlanillaComun.Respuesta(
                asiento, asiento.Codigo, true, armado.Personas, armado.NombresCuenta, new List<string>());
        }

        private static void Exigir(AsientoPlanillaArmado armado)
        {
            if (armado.Errores.Count > 0)
            {
                throw new InvalidOperationException(string.Join(" ", armado.Errores.Take(5)));
            }
        }
    }

    public class AnularAsientoPlanillaCommandHandler : IRequestHandler<AnularAsientoPlanillaCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public AnularAsientoPlanillaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Task<Unit> Handle(AnularAsientoPlanillaCommand request, CancellationToken cancellationToken)
            => _uow.ExecuteInTransactionAsync(
                async token =>
                {
                    var cierre = await AsientoPlanillaComun.CierreAsync(
                        _uow, request.Year, request.WeekCode, request.TipoTrabajadorCode, token);
                    var codigo = cierre?.AsientoContable?.Trim();
                    if (string.IsNullOrEmpty(codigo))
                    {
                        throw new InvalidOperationException("El periodo no tiene asiento contable.");
                    }

                    // La anulación también deja la semana sin asiento.
                    await AsientoAnulacionService.AnularAsync(_uow, codigo, token);
                    await _uow.SaveChangesAsync(token);
                    return Unit.Value;
                },
                IsolationLevel.ReadCommitted,
                cancellationToken);
    }
}
