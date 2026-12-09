using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.DeleteCorrida;

public sealed class DeleteCorridaCommandHandler : IRequestHandler<DeleteCorridaCommand, PlaniMensajeResponse>
{
    private readonly IUnitOfWork _uow;

    public DeleteCorridaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PlaniMensajeResponse> Handle(DeleteCorridaCommand request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);
        var periodo = request.PeriodCode.Trim();
        var proceso = request.NumeroProceso.Trim();
        var tx = _uow.Logistica.Transacciones;

        var corrida = await tx.PlaniCorridas.Query()
            .FirstOrDefaultAsync(c => c.PlantaCode == planta && c.PeriodCode == periodo && c.NumeroProceso == proceso, ct)
            ?? throw new KeyNotFoundException("La corrida no existe.");

        tx.PlaniCorridas.Remove(corrida);

        var mensaje = $"Corrida eliminada: {periodo} / {proceso}";
        await tx.PlaniLogs.AddAsync(new PlaniLog
        {
            PlantaCode = planta,
            Origen = nameof(DeleteCorridaCommandHandler),
            Tipo = "INFO",
            Mensaje = mensaje,
            Fecha = DateTime.UtcNow
        }, ct);

        await _uow.SaveChangesAsync(ct);
        return new PlaniMensajeResponse(mensaje);
    }
}
