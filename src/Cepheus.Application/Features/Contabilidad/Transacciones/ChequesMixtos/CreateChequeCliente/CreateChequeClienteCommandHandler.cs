using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.CreateChequeCliente
{
    /// <summary>Alta de un cheque de cliente (tipo Clientes). Usa la misma tabla y correlativo que Pagos a Proveedores.</summary>
    public class CreateChequeClienteCommandHandler : IRequestHandler<CreateChequeClienteCommand, ChequeMixtoResponse>
    {
        private const int MaxAttempts = 3;

        private readonly IUnitOfWork _uow;

        public CreateChequeClienteCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeMixtoResponse> Handle(CreateChequeClienteCommand request, CancellationToken cancellationToken)
        {
            var clienteCode = request.ClienteCode.Trim().ToUpperInvariant();
            var cliente = await _uow.Facturacion.Maestros.Clientes.Query().AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == clienteCode, cancellationToken)
                ?? throw new KeyNotFoundException($"Cliente {clienteCode} no encontrado.");

            var proveedor = await ChequeMixtoRules.ResolveProveedorDeClienteAsync(_uow, clienteCode, cancellationToken)
                ?? throw new InvalidOperationException(
                    $"El cliente {clienteCode} (RUC {cliente.DocumentNumber?.Trim()}) no está registrado como proveedor: " +
                    "un cheque de cliente requiere el mismo RUC en ambos maestros.");

            if (proveedor.Code != PagoProveedorRules.Normalize(request.ProveedorCode))
            {
                throw new InvalidOperationException("El proveedor del cheque debe ser el que tiene el mismo RUC del cliente.");
            }

            for (var attempt = 1; ; attempt++)
            {
                var pago = new PagoProveedor
                {
                    Code = await PagoProveedorRules.NextCodeAsync(_uow, cancellationToken),
                    Estado = EstadoPagoProveedor.Pendiente,
                    Tipo = TipoPagoProveedor.Clientes,
                    ClienteCode = clienteCode
                };

                await PagoProveedorRules.ApplyCabeceraAsync(_uow, pago, request, true, cancellationToken);

                await _uow.Contabilidad.Transacciones.PagosProveedor.AddAsync(pago, cancellationToken);

                try
                {
                    await _uow.SaveChangesAsync(cancellationToken);
                }
                catch (DbUpdateException) when (attempt < MaxAttempts)
                {
                    _uow.ClearTracking();
                    continue;
                }

                var code = pago.Code;
                _uow.ClearTracking();

                return (await ChequeMixtoMapper.LoadAsync(_uow, code, cancellationToken))!;
            }
        }
    }
}
