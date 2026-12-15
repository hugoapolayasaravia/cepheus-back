using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.NotaIngresos.Common;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicioSalida.Common;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.Common;
using Cepheus.Application.Features.Logistica.Transacciones.Pedidos.Common;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Domain.Logistica.Enum;
using Cepheus.Domain.Logistica.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesServicio.CreateOrdenServicio;

/// <summary>
/// La orden, sus líneas y su vale de salida se confirman con UN solo SaveChanges (una sola transacción). Crear NO mueve stock:
/// el stock y los materiales de la OT se tocan al Procesar.
/// </summary>
public sealed class CreateOrdenServicioCommandHandler
    : IRequestHandler<CreateOrdenServicioCommand, OrdenServicioResponse>
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public CreateOrdenServicioCommandHandler(IUnitOfWork uow, ICurrentUserService currentUser)
    {
        _uow = uow;
        _currentUser = currentUser;
    }

    public async Task<OrdenServicioResponse> Handle(CreateOrdenServicioCommand request, CancellationToken ct)
    {
        var planta = OrdenServicioRules.Normalize(request.PlantaCode);

        if (!await _uow.Comunes.Plantas.Query().AsNoTracking().AnyAsync(p => p.Code == planta, ct))
            throw new KeyNotFoundException($"La planta {planta} no existe.");

        var comprobanteCode = OrdenServicioRules.Normalize(request.ComprobantePagoCode);
        var proveedor = OrdenServicioRules.Normalize(request.ProveedorCode);
        var moneda = OrdenServicioRules.Normalize(request.MonedaCode);
        var formaPago = OrdenServicioRules.Normalize(request.FormaPagoCode);
        var comprador = OrdenServicioRules.Normalize(request.CompradorCode);
        var lugarEnvio = OrdenServicioRules.Normalize(request.LugarEnvioCode);
        var tramite = OrdenServicioRules.Normalize(request.TramiteCode);
        var notaCompra = OrdenServicioRules.NormalizeOrNull(request.NotaCompraCode);
        var unidadNegocio = OrdenServicioRules.Normalize(request.UnidadNegocioCode);
        var trabajador = OrdenServicioRules.Normalize(request.TrabajadorCode);

        var comprobante = await OrdenServicioRules.ValidateHeaderAsync(
            _uow, comprobanteCode, proveedor, moneda, formaPago, comprador, lugarEnvio, tramite,
            notaCompra, unidadNegocio, trabajador, ct);

        // PB: la guía (09) no lleva número de documento; los demás sí.
        var esGuia = comprobante.Code == OrdenServicioRules.ComprobanteGuia;
        var numeroDocumento = esGuia ? null : request.NumeroDocumento?.Trim();

        if (!esGuia && string.IsNullOrWhiteSpace(numeroDocumento))
            throw new InvalidOperationException("Debe indicar el número de documento.");

        // Cierre de período, tope de 4 meses y fechas no mayores a la fecha de proceso (mismas reglas que Nota de Ingreso).
        await NotaIngresoRules.ValidateDatesAsync(_uow, planta, request.FechaEmision, request.FechaRecepcion, ct);

        if (!esGuia &&
            await OrdenServicioRules.ExistsDocumentoAsync(
                _uow, comprobante.Code, proveedor, numeroDocumento!, null, null, ct))
        {
            throw new InvalidOperationException(
                "Ya existe una Orden de Servicio con el mismo tipo de documento, proveedor y número.");
        }

        // Nota de Crédito (07): hereda proveedor, moneda, forma de pago y tipo de cambio del documento referenciado.
        var esNotaCredito = comprobante.Code == OrdenServicioRules.ComprobanteNotaCredito;
        OrdenServicio? original = null;
        string? referenciaCode = null, numeroReferencia = null, motivoNc = null;
        if (esNotaCredito)
        {
            referenciaCode = OrdenServicioRules.NormalizeOrNull(request.ComprobantePagoReferenciaCode)
                ?? throw new InvalidOperationException("Debe indicar el tipo de documento de referencia.");
            numeroReferencia = request.NumeroReferencia?.Trim();
            if (string.IsNullOrWhiteSpace(numeroReferencia))
                throw new InvalidOperationException("Ingresar la serie y el número de referencia.");
            motivoNc = OrdenServicioRules.NormalizeOrNull(request.MotivoDevolucionCode)
                ?? throw new InvalidOperationException("Debe indicar el motivo de la Nota de Crédito.");
            if (motivoNc != NotaIngresoRules.MotivoAjuste && motivoNc != NotaIngresoRules.MotivoDevolucion)
                throw new InvalidOperationException("El motivo de la Nota de Crédito solo puede ser 01 (descuento por precio) o 02 (devolución de material).");

            original = await _uow.Logistica.Transacciones.OrdenesServicio.Query().AsNoTracking()
                .Include(x => x.Detalles)
                .Where(x => x.PlantaCode == planta
                            && x.ComprobantePagoCode == referenciaCode
                            && x.ProveedorCode == proveedor
                            && x.NumeroDocumento == numeroReferencia
                            && x.Estado != EstadoOrdenServicio.Anulado)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(ct)
                ?? throw new InvalidOperationException("No existe el documento de referencia (Orden de Servicio vigente). Verifique.");
            moneda = original.MonedaCode;
            formaPago = original.FormaPagoCode;
        }

        var tipoCambio = esNotaCredito
            ? original!.TipoCambio
            : await NotaIngresoRules.ResolveTipoCambioAsync(_uow, moneda, request.FechaEmision, ct);

        var os = new OrdenServicio
        {
            PlantaCode = planta,
            ComprobantePagoCode = comprobante.Code,
            NumeroDocumento = numeroDocumento,
            ProveedorCode = proveedor,
            MonedaCode = moneda,
            FormaPagoCode = formaPago,
            FechaEmision = request.FechaEmision,
            FechaRecepcion = request.FechaRecepcion,
            TipoCambio = tipoCambio,
            Estado = EstadoOrdenServicio.Pendiente,
            CompradorCode = comprador,
            LugarEnvioCode = lugarEnvio,
            TramiteCode = tramite,
            NotaCompraCode = notaCompra,
            UnidadNegocioCode = unidadNegocio,
            Observaciones1 = string.IsNullOrWhiteSpace(request.Observaciones1) ? null : request.Observaciones1.Trim(),
            Observaciones2 = string.IsNullOrWhiteSpace(request.Observaciones2) ? null : request.Observaciones2.Trim(),
            FacturarA = string.IsNullOrWhiteSpace(request.FacturarA) ? null : request.FacturarA.Trim(),
            MotivoCode = string.IsNullOrWhiteSpace(request.MotivoCode) ? null : request.MotivoCode.Trim(),
            ComprobantePagoReferenciaCode = referenciaCode,
            NumeroReferencia = numeroReferencia,
            MotivoDevolucionCode = motivoNc
        };

        var item = 0;
        var origenesPorItem = new List<(int Item, OrdenServicioPedidoOrigenRequest Origen)>();
        foreach (var lineaIn in request.Detalles)
        {
            var linea = lineaIn;
            if (esNotaCredito)
                linea = ArmarLineaNotaCredito(original!, lineaIn, motivoNc!);

            var detalle = await OrdenServicioRules.BuildDetalleAsync(_uow, planta, linea, ct);
            detalle.ItemNumber = ++item;
            os.Detalles.Add(detalle);

            if (linea.Origenes is { Count: > 0 })
            {
                await ValidarOrigenesAsync(planta, linea, ct);
                foreach (var o in linea.Origenes)
                    origenesPorItem.Add((detalle.ItemNumber, o));
            }
        }

        await OrdenServicioTotalsCalculator.ApplyOnCreateAsync(_uow, os, comprobante, ct);

        os.Code = await OrdenServicioRules.NextCodeAsync(_uow, planta, ct);
        foreach (var detalle in os.Detalles)
            detalle.OrdenServicioCode = os.Code;

        // Requisiciones de origen (legacy PedidoVarios): vínculo por línea y actualización de saldo/estado del pedido.
        var tomado = new Dictionary<(string Pedido, int Item), decimal>();
        foreach (var (itemOs, o) in origenesPorItem)
        {
            var pedidoCode = o.PedidoCode.Trim().ToUpperInvariant();
            os.Detalles.First(d => d.ItemNumber == itemOs).Origenes.Add(new OrdenServicioPedidoOrigen
            {
                PlantaCode = planta,
                OrdenServicioCode = os.Code,
                OrdenServicioItemNumber = itemOs,
                PedidoCode = pedidoCode,
                PedidoItemNumber = o.PedidoItemNumber,
                CantidadTomada = o.CantidadTomada
            });
            tomado[(pedidoCode, o.PedidoItemNumber)] =
                tomado.GetValueOrDefault((pedidoCode, o.PedidoItemNumber)) + o.CantidadTomada;
        }

        if (tomado.Count > 0)
        {
            await PedidoCompraSync.ApplyAsync(
                _uow, planta, tomado.Keys.ToList(), tomado, null, null,
                (os.Code, proveedor, _currentUser.FullName), ct);
        }

        // Vale de salida asociado (mismo número que la orden): responsable, fecha de entrega y líneas en soles.
        os.ValeSalidaCode = os.Code;
        os.ValeSalida = OrdenServicioSalidaSync.CreateFor(os, trabajador);
        await OrdenServicioSalidaSync.RecalculateAsync(_uow, os.ValeSalida, ct);

        await _uow.Logistica.Transacciones.OrdenesServicio.AddAsync(os, ct);

        try
        {
            await _uow.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            var detalleError = ex.InnerException?.Message ?? ex.Message;
            throw new InvalidOperationException($"Error al guardar la Orden de Servicio: {detalleError}", ex);
        }

        return await OrdenServicioReader.GetAsync(_uow, planta, os.Code, ct);
    }
    /// <summary>
    /// Nota de Crédito: la línea acredita un ítem de la orden referenciada. Motivo 02 (devolución): cantidad ≤ la original,
    /// con el precio y descuento originales. Motivo 01 (descuento por precio): misma cantidad, precio y descuento nuevos.
    /// </summary>
    private static OrdenServicioDetalleRequest ArmarLineaNotaCredito(OrdenServicio original, OrdenServicioDetalleRequest l, string motivo)
    {
        var o = original.Detalles.FirstOrDefault(d => d.ItemNumber == l.ItemReferencia)
            ?? throw new InvalidOperationException("Cada línea de la Nota de Crédito debe corresponder a un ítem de la orden referenciada.");

        var devolucion = motivo == NotaIngresoRules.MotivoDevolucion;
        if (devolucion)
        {
            if (l.Cantidad > o.Cantidad)
                throw new InvalidOperationException($"La cantidad del ítem {o.ItemNumber} no puede superar la de la orden referenciada ({o.Cantidad}).");
        }
        else if (l.Cantidad != o.Cantidad)
        {
            throw new InvalidOperationException($"En un descuento por precio la cantidad del ítem {o.ItemNumber} debe ser {o.Cantidad}.");
        }

        return new OrdenServicioDetalleRequest
        {
            ArticuloCode = o.ArticuloCode,
            Glosa = o.Glosa,
            Cantidad = devolucion ? l.Cantidad : o.Cantidad,
            Precio = devolucion ? o.Precio : l.Precio,
            Descuento = devolucion ? o.Descuento : l.Descuento,
            TipoValeCode = o.TipoValeCode,
            SubCentroCostoCode = o.SubCentroCostoCode,
            SubCentroEjecutorCode = o.SubCentroEjecutorCode,
            OrdenTrabajoCode = o.OrdenTrabajoCode
        };
    }

    /// <summary>
    /// Las requisiciones de origen deben ser de la planta, estar Aprobadas o con compra parcial, tener saldo
    /// suficiente y sumar exactamente la cantidad de la línea.
    /// </summary>
    private async Task ValidarOrigenesAsync(string planta, OrdenServicioDetalleRequest linea, CancellationToken ct)
    {
        var suma = linea.Origenes!.Sum(o => o.CantidadTomada);
        if (Math.Abs(suma - linea.Cantidad) > 0.005m)
            throw new InvalidOperationException(
                $"Artículo {linea.ArticuloCode}: la cantidad ({linea.Cantidad}) no coincide con la suma de las requisiciones de origen ({suma}).");

        foreach (var o in linea.Origenes!)
        {
            if (o.CantidadTomada <= 0)
                throw new InvalidOperationException($"Requisición {o.PedidoCode}/{o.PedidoItemNumber}: la cantidad debe ser mayor a cero.");

            var pedidoCode = o.PedidoCode.Trim().ToUpperInvariant();
            var det = await _uow.Logistica.Transacciones.PedidoDetalles.Query().AsNoTracking()
                .Include(d => d.Pedido)
                .FirstOrDefaultAsync(d => d.PlantaCode == planta && d.PedidoCode == pedidoCode && d.ItemNumber == o.PedidoItemNumber, ct)
                ?? throw new KeyNotFoundException($"La línea {o.PedidoItemNumber} de la requisición {planta}/{pedidoCode} no existe.");

            if (det.Pedido.EstadoPedido is not (EstadoPedido.Aprobado or EstadoPedido.CompraParcial or EstadoPedido.EnCompra))
                throw new InvalidOperationException($"La requisición {pedidoCode} no está aprobada.");

            var saldo = det.CantidadArticulo - det.CantidadEnCompra;
            if (o.CantidadTomada > saldo)
                throw new InvalidOperationException(
                    $"Requisición {pedidoCode}/{o.PedidoItemNumber}: la cantidad ({o.CantidadTomada}) supera el saldo por atender ({saldo}).");
        }
    }
}
