using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.OrdenServicioDetalles.Common;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.OrdenServicioDetalles.DeleteOrdenServicioDetalle;

public sealed class DeleteOrdenServicioDetalleCommandHandler
    : IRequestHandler<DeleteOrdenServicioDetalleCommand, OrdenServicioResponse>
{
    private readonly IUnitOfWork _uow;

    public DeleteOrdenServicioDetalleCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<OrdenServicioResponse> Handle(DeleteOrdenServicioDetalleCommand request, CancellationToken ct)
    {
        var planta = OrdenServicioRules.Normalize(request.PlantaCode);
        var code = OrdenServicioRules.Normalize(request.OrdenServicioCode);

        var os = await OrdenServicioDetalleOperations.LoadEditableAsync(_uow, planta, code, ct);

        var linea = os.Detalles.FirstOrDefault(d => d.ItemNumber == request.ItemNumber)
            ?? throw new KeyNotFoundException(
                $"La línea {request.ItemNumber} no existe en la Orden de Servicio {planta}/{code}.");

        if (os.Detalles.Count == 1)
            throw new InvalidOperationException("La Orden de Servicio debe conservar al menos una línea de detalle.");

        // Si la línea atendía requisiciones, se libera su cantidad (la línea y sus orígenes se eliminan en cascada).
        var origenes = await _uow.Logistica.Transacciones.OrdenServicioPedidoOrigenes.Query().AsNoTracking()
            .Where(o => o.PlantaCode == planta && o.OrdenServicioCode == code && o.OrdenServicioItemNumber == linea.ItemNumber)
            .Select(o => new { o.PedidoCode, o.PedidoItemNumber })
            .ToListAsync(ct);
        if (origenes.Count > 0)
            await PedidoCompraSync.ApplyAsync(
                _uow, planta, origenes.Select(o => (o.PedidoCode, o.PedidoItemNumber)).ToList(),
                null, code, linea.ItemNumber, null, ct);

        os.Detalles.Remove(linea);
        _uow.Logistica.Transacciones.OrdenServicioDetalles.Remove(linea);

        var comprobante = await _uow.Comunes.ComprobantesPago.Query().AsNoTracking()
            .FirstAsync(c => c.Code == os.ComprobantePagoCode, ct);
        await OrdenServicioTotalsCalculator.RecalculateAsync(_uow, os, comprobante, ct);

        await OrdenServicioDetalleOperations.SyncValeAsync(_uow, os, ct);

        await OrdenServicioDetalleOperations.SaveAsync(_uow, ct);

        return await OrdenServicioReader.GetAsync(_uow, planta, code, ct);
    }
}
