using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Maestros.ControlCierres.Common;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.EjecutarCorrida;

public sealed class EjecutarCorridaCommandHandler : IRequestHandler<EjecutarCorridaCommand, EjecutarCorridaResponse>
{
    private readonly IUnitOfWork _uow;

    public EjecutarCorridaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<EjecutarCorridaResponse> Handle(EjecutarCorridaCommand request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);

        var plantaValida = await _uow.Comunes.Plantas.Query().AsNoTracking()
            .AnyAsync(p => p.Code == planta && p.IsActive && p.HasWarehouse, ct);
        if (!plantaValida)
            throw new KeyNotFoundException($"La planta {planta} no existe o no tiene almacén.");

        var periodo = request.PeriodCode?.Trim();
        if (string.IsNullOrEmpty(periodo))
        {
            var ultimoCierre = await _uow.Logistica.Maestros.ControlCierres.Query().AsNoTracking()
                .Where(c => c.PlantaCode == planta)
                .OrderByDescending(c => c.PeriodCode)
                .Select(c => c.PeriodCode)
                .FirstOrDefaultAsync(ct);

            if (ultimoCierre is null)
                throw new InvalidOperationException(
                    $"La planta {planta} no tiene períodos cerrados: indique el período a planificar.");

            periodo = ControlCierreRules.NextPeriod(ultimoCierre);
        }

        var filtro = await _uow.Logistica.Transacciones.PlaniFiltros.Query().AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == request.FiltroId && f.PlantaCode == planta && f.IsActive, ct)
            ?? throw new KeyNotFoundException("Filtro no encontrado o inactivo para la planta.");

        var solicitud = new PlaniSolicitud(
            planta,
            periodo,
            request.FechaCierre?.Date ?? PlaniRules.FechaCierreDe(periodo),
            filtro,
            request.Metodo,
            request.FactorColchon);

        try
        {
            return await _uow.ExecuteInTransactionAsync(
                async token =>
                {
                    // Una corrida por planta a la vez (el legacy reconstruía tablas de trabajo por planta).
                    await _uow.AcquireAppLockAsync($"PLANIFICACOMPRAS:{planta}", 3000, token);

                    var r = await PlaniMotor.EjecutarAsync(_uow, solicitud, token);

                    return new EjecutarCorridaResponse(
                        r.CorridaId, planta, periodo, r.NumeroProceso, r.ArticulosProcesados,
                        r.ArticulosConSugerencia, r.LineasSugeridas, r.ImporteTotalSugerido,
                        r.DuracionSegundos, r.Mensaje);
                },
                IsolationLevel.ReadCommitted,
                ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Un dato cambió durante la planificación. Intente nuevamente.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await RegistrarErrorAsync(planta, ex);
            throw;
        }
    }

    /// <summary>La transacción ya se revirtió: deja constancia del error en pln_log (equivale al INSERT ... 'ERROR' del legacy).</summary>
    private async Task RegistrarErrorAsync(string planta, Exception ex)
    {
        try
        {
            _uow.ClearTracking();

            var mensaje = ex.Message.Length > 480 ? ex.Message[..480] : ex.Message;
            await _uow.Logistica.Transacciones.PlaniLogs.AddAsync(new PlaniLog
            {
                PlantaCode = planta,
                Origen = nameof(EjecutarCorridaCommandHandler),
                Tipo = "ERROR",
                Mensaje = mensaje,
                Fecha = DateTime.UtcNow
            }, CancellationToken.None);
            await _uow.SaveChangesAsync(CancellationToken.None);
        }
        catch
        {
            // El registro del error nunca debe tapar el error original.
        }
    }
}
