using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Formulas.SetFormulaActiva;

public sealed class SetFormulaActivaCommandHandler : IRequestHandler<SetFormulaActivaCommand, PlaniMensajeResponse>
{
    private readonly IUnitOfWork _uow;

    public SetFormulaActivaCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PlaniMensajeResponse> Handle(SetFormulaActivaCommand request, CancellationToken ct)
    {
        var concepto = request.ConceptoCode.Trim().ToUpperInvariant();
        var opcion = request.OpcionCode.Trim().ToUpperInvariant();
        var tx = _uow.Logistica.Transacciones;

        var entidadConcepto = await tx.PlaniFormulaConceptos.Query()
            .FirstOrDefaultAsync(c => c.Code == concepto, ct)
            ?? throw new KeyNotFoundException($"Concepto no existe: {concepto}");

        var opciones = await tx.PlaniFormulaOpciones.Query()
            .Where(o => o.ConceptoCode == concepto)
            .ToListAsync(ct);

        var elegida = opciones.FirstOrDefault(o => o.Code == opcion)
            ?? throw new KeyNotFoundException($"Opción {opcion} no existe para el concepto {concepto}.");

        foreach (var o in opciones)
            o.IsActive = o.Code == opcion;

        entidadConcepto.FormulaDefault = elegida.Formula;

        var mensaje = $"Fórmula activa: {concepto} = {opcion} ({elegida.Descripcion})";
        await tx.PlaniLogs.AddAsync(new PlaniLog
        {
            Origen = nameof(SetFormulaActivaCommandHandler),
            Tipo = "INFO",
            Mensaje = mensaje.Length > 500 ? mensaje[..500] : mensaje,
            Fecha = DateTime.UtcNow
        }, ct);

        await _uow.SaveChangesAsync(ct);
        return new PlaniMensajeResponse(mensaje);
    }
}
