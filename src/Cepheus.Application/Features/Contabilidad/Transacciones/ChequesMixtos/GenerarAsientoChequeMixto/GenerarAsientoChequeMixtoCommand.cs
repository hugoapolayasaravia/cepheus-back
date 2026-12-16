using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GenerarAsientoChequeMixto
{
    public record GenerarAsientoChequeMixtoCommand(string Code) : IRequest<ChequeMixtoResponse>;

    /// <summary>
    /// Legacy ue_set_btn_generar + fc_genasicanprv: igual que Pagos a Proveedores, y la diferencia entre el cargo a los
    /// documentos de compra y el abono (retención + banco por el total neto) va a la cuenta de diferencia configurada.
    /// </summary>
    public class GenerarAsientoChequeMixtoCommandHandler
        : IRequestHandler<GenerarAsientoChequeMixtoCommand, ChequeMixtoResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly IChequeMixtoSettings _settings;

        public GenerarAsientoChequeMixtoCommandHandler(IUnitOfWork uow, IChequeMixtoSettings settings)
        {
            _uow = uow;
            _settings = settings;
        }

        public async Task<ChequeMixtoResponse> Handle(
            GenerarAsientoChequeMixtoCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            try
            {
                await _uow.ExecuteInTransactionAsync(async ct =>
                {
                    var pago = await _uow.Contabilidad.Transacciones.PagosProveedor.Query()
                        .Include(p => p.Detalles)
                        .FirstOrDefaultAsync(p => p.Code == code, ct)
                        ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

                    ChequeMixtoRules.EnsureTipoMixto(pago);
                    var esCliente = pago.Tipo == TipoPagoProveedor.Clientes;

                    if (pago.Estado != EstadoPagoProveedor.Pendiente)
                    {
                        throw new InvalidOperationException("Asiento no puede ser generado: el cheque no está Pendiente.");
                    }

                    if (!string.IsNullOrWhiteSpace(pago.AsientoCancelacionCode))
                    {
                        throw new InvalidOperationException(
                            $"El asiento de cancelación {pago.AsientoCancelacionCode.Trim()} ya fue generado.");
                    }

                    if (string.IsNullOrWhiteSpace(pago.NumeroCheque)
                        && !pago.Canje
                        && pago.NumeroControl != PagoProveedorRules.SinCheque)
                    {
                        throw new InvalidOperationException("Nro. de Cheque no registrado ...");
                    }

                    var ventas = await _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Query().AsNoTracking()
                        .Where(r => r.ChequeCode == code && r.ChequeType == ChequeMixtoRules.TipoVenta)
                        .OrderBy(r => r.TypeCode).ThenBy(r => r.DocumentNumber)
                        .ToListAsync(ct);

                    // Cheque de cliente: puede pagar solo documentos de venta.
                    if (pago.Detalles.Count == 0 && !(esCliente && ventas.Count > 0))
                    {
                        throw new InvalidOperationException($"Cancelación {code} no registra documentos de compra ... Reintente ...");
                    }

                    if (pago.TotalSol <= 0)
                    {
                        throw new InvalidOperationException("El total a pagar debe ser mayor a cero.");
                    }

                    var sinProvision = pago.Detalles.FirstOrDefault(
                        d => string.IsNullOrWhiteSpace(d.AsientoProvisionCode)
                             || d.AsientoProvisionCode.Trim().Length != PagoProveedorRules.AsientoLength);
                    if (sinProvision is not null)
                    {
                        throw new InvalidOperationException(
                            $"Documento {sinProvision.ComprobantePagoCode} {sinProvision.NumeroDocumento} no registra Asiento de provision ... Reintente ...");
                    }

                    await PagoProveedorRules.EnsurePeriodOpenAsync(_uow, pago.FechaEmision, ct);

                    var proveedor = await _uow.Logistica.Maestros.Proveedores.Query()
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.Code == pago.ProveedorCode, ct)
                        ?? throw new KeyNotFoundException($"Proveedor {pago.ProveedorCode} no encontrado.");

                    var plantilla = await AsientoCancelacionProveedorGenerator.GetPlantillaAsync(_uow, ct);

                    if (pago.RetencionSol > 0 && !pago.Detraccion)
                    {
                        pago.NumeroComprobanteRetencion =
                            await ComprobanteRetencionNumerador.TomarAsync(_uow, pago.PlantaCode, ct);
                        pago.FechaComprobanteRetencion = pago.FechaEmision.Date;
                        pago.Estado = EstadoPagoProveedor.Procesado;
                    }

                    ChequeClienteContexto? contexto = null;
                    if (esCliente)
                    {
                        var clienteCode = (pago.ClienteCode ?? string.Empty).Trim();
                        var cliente = await _uow.Facturacion.Maestros.Clientes.Query().AsNoTracking()
                            .FirstOrDefaultAsync(c => c.Code == clienteCode, ct)
                            ?? throw new KeyNotFoundException($"Cliente {clienteCode} no encontrado.");
                        contexto = new ChequeClienteContexto(clienteCode, cliente.Name ?? string.Empty, ventas);
                    }

                    var asiento = await AsientoCancelacionProveedorGenerator.BuildAsync(
                        _uow, pago, proveedor, plantilla, ct, _settings, contexto);

                    pago.AsientoCancelacionCode = asiento.Codigo;

                    await _uow.SaveChangesAsync(ct);
                    return true;
                }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "El cheque fue modificado por otro proceso. Recargue los datos e intente nuevamente.");
            }

            _uow.ClearTracking();
            return (await ChequeMixtoMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
