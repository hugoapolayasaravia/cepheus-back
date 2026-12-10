using System.Data;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.CreatePedido;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GenerarPedido;

public sealed class GenerarPedidoCommandHandler : IRequestHandler<GenerarPedidoCommand, GenerarPedidoResponse>
{
    private const int MaxDescripcion = 80;

    private readonly IUnitOfWork _uow;
    private readonly ISender _sender;

    public GenerarPedidoCommandHandler(IUnitOfWork uow, ISender sender)
    {
        _uow = uow;
        _sender = sender;
    }

    public async Task<GenerarPedidoResponse> Handle(GenerarPedidoCommand request, CancellationToken ct)
    {
        var planta = PlaniRules.NormalizePlanta(request.PlantaCode);
        var periodo = request.PeriodCode.Trim();
        var proceso = request.NumeroProceso.Trim();
        var tx = _uow.Logistica.Transacciones;

        var corrida = await tx.PlaniCorridas.Query().AsNoTracking()
            .FirstOrDefaultAsync(c => c.PlantaCode == planta && c.PeriodCode == periodo && c.NumeroProceso == proceso, ct)
            ?? throw new KeyNotFoundException($"La corrida {periodo} / {proceso} de la planta {planta} no existe.");

        var ids = request.Lineas.Select(l => l.SugerenciaId).Distinct().ToList();
        if (ids.Count != request.Lineas.Count)
            throw new InvalidOperationException("Hay sugerencias repetidas en la selección.");

        return await _uow.ExecuteInTransactionAsync(async token =>
        {
            var sugerencias = await tx.PlaniSugerencias.Query()
                .Include(s => s.Articulo).ThenInclude(a => a.UnidadMedida)
                .Where(s => s.CorridaId == corrida.Id && ids.Contains(s.Id))
                .ToListAsync(token);

            if (sugerencias.Count != ids.Count)
                throw new KeyNotFoundException("Alguna sugerencia no pertenece a la corrida indicada.");

            var yaProcesada = sugerencias.FirstOrDefault(s => s.Estado != EstadoPlaniSugerencia.Pendiente);
            if (yaProcesada is not null)
                throw new InvalidOperationException(
                    $"El artículo {yaProcesada.ArticuloCode} ya fue procesado" +
                    (yaProcesada.PedidoCode is null ? "." : $" en el pedido {yaProcesada.PedidoCode}."));

            var cantidades = request.Lineas.ToDictionary(l => l.SugerenciaId, l => l.Cantidad);
            var detalles = new List<CreatePedidoDetalleLineaInput>();

            foreach (var s in sugerencias.OrderBy(s => s.NumeroOrden, StringComparer.Ordinal))
            {
                var cantidad = cantidades[s.Id] ?? s.CantidadSugerida;
                if (cantidad <= 0m)
                    throw new InvalidOperationException(
                        $"El artículo {s.ArticuloCode} no tiene cantidad a pedir (sugerida 0). Indique una cantidad.");

                var nombre = s.Articulo.Name.Trim();
                detalles.Add(new CreatePedidoDetalleLineaInput(
                    s.ArticuloCode,
                    nombre.Length > MaxDescripcion ? nombre[..MaxDescripcion] : nombre,
                    s.Articulo.UnidadMedidaCode,
                    s.PrecioPromedio,
                    cantidad,
                    s.ProveedorCode));
            }

            var observaciones = string.IsNullOrWhiteSpace(request.Observaciones)
                ? $"Planificación de compras {PlaniRules.NombreMes(periodo)} - proceso {proceso}"
                : request.Observaciones.Trim();

            var pedido = await _sender.Send(new CreatePedidoCommand(
                planta,
                request.TipoPedidoCode,
                request.TipoValeCode,
                request.TramiteCode,
                request.SubCentroCostoCode,
                request.TrabajadorCode,
                null,
                request.UnidadNegocioCode,
                request.FechaEntrega,
                observaciones,
                detalles), token);

            foreach (var s in sugerencias)
            {
                s.Estado = EstadoPlaniSugerencia.Procesada;
                s.PedidoCode = pedido.Code;
            }

            var mensaje = $"Pedido {pedido.Code} generado desde la corrida {periodo} / {proceso} con {detalles.Count} línea(s).";
            await tx.PlaniLogs.AddAsync(new PlaniLog
            {
                PlantaCode = planta,
                CorridaId = corrida.Id,
                Origen = nameof(GenerarPedidoCommandHandler),
                Tipo = "INFO",
                Mensaje = mensaje,
                Fecha = DateTime.UtcNow
            }, token);

            await _uow.SaveChangesAsync(token);

            return new GenerarPedidoResponse(planta, pedido.Code, detalles.Count, pedido.TotalPedido, mensaje);
        }, IsolationLevel.ReadCommitted, ct);
    }
}
