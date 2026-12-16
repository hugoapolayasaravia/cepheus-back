using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using Cepheus.Domain.Contabilidad.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.UpdateChequeMixto
{
    /// <summary>
    /// Legacy ue_set_btn_mod_dw: con asiento generado no se edita; con documentos ya cargados (de compra o de venta)
    /// no se cambia el proveedor ni la fecha de emisión.
    /// </summary>
    public class UpdateChequeMixtoCommandHandler : IRequestHandler<UpdateChequeMixtoCommand, ChequeMixtoResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateChequeMixtoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeMixtoResponse> Handle(UpdateChequeMixtoCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim();

            await _uow.ExecuteInTransactionAsync(async ct =>
            {
                var pago = await _uow.Contabilidad.Transacciones.PagosProveedor.Query()
                    .Include(p => p.Detalles)
                    .FirstOrDefaultAsync(p => p.Code == code, ct)
                    ?? throw new KeyNotFoundException($"Cheque {code} no encontrado.");

                ChequeMixtoRules.EnsureTipoMixto(pago);
                PagoProveedorRules.EnsureEditable(pago, pago.Tipo);

                var tieneVenta = await _uow.Facturacion.Transacciones.ChequesMixtosDocumentos.Query().AsNoTracking()
                    .AnyAsync(r => r.ChequeCode == code && r.ChequeType == ChequeMixtoRules.TipoVenta, ct);

                var permiteCambio = pago.Detalles.Count == 0 && !tieneVenta;

                await PagoProveedorRules.ApplyCabeceraAsync(_uow, pago, request, permiteCambio, ct);

                if (permiteCambio)
                {
                    var proveedor = await _uow.Logistica.Maestros.Proveedores.Query().AsNoTracking()
                        .FirstAsync(p => p.Code == pago.ProveedorCode, ct);
                    if (pago.Tipo == TipoPagoProveedor.Clientes)
                    {
                        // Cheque de cliente: el cliente es el elegido y el proveedor el de su mismo RUC.
                        var clienteCode = (request.ClienteCode ?? string.Empty).Trim().ToUpperInvariant();
                        var proveedorDelCliente = await ChequeMixtoRules.ResolveProveedorDeClienteAsync(_uow, clienteCode, ct);
                        if (proveedorDelCliente is null || proveedorDelCliente.Code != pago.ProveedorCode)
                        {
                            throw new InvalidOperationException(
                                "El proveedor del cheque debe ser el que tiene el mismo RUC del cliente.");
                        }

                        pago.ClienteCode = clienteCode;
                    }
                    else
                    {
                        pago.ClienteCode = await ChequeMixtoRules.ResolveClienteCodeAsync(_uow, proveedor, ct);
                    }
                }

                await ChequeMixtoRules.ResyncVentaHeaderAsync(_uow, pago, ct);

                await _uow.SaveChangesAsync(ct);
                return true;
            }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);

            _uow.ClearTracking();
            return (await ChequeMixtoMapper.LoadAsync(_uow, code, cancellationToken))!;
        }
    }
}
