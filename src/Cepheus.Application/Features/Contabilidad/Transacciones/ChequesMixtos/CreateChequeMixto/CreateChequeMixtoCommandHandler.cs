using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.PagosProveedor.Common;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using Cepheus.Domain.Contabilidad.Enum;
using Cepheus.Domain.Contabilidad.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.CreateChequeMixto
{
    /// <summary>
    /// Legacy w_com_reg_cheques_mixtos (ue_set_btn_agr_var + ue_set_btn_grb_data, paso 1): crea la operación Pendiente
    /// (tabla de cheques de compras, tipo Mixtos) con el proveedor y el cliente que tiene su mismo RUC.
    /// </summary>
    public class CreateChequeMixtoCommandHandler : IRequestHandler<CreateChequeMixtoCommand, ChequeMixtoResponse>
    {
        private const int MaxAttempts = 3;

        private readonly IUnitOfWork _uow;

        public CreateChequeMixtoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ChequeMixtoResponse> Handle(CreateChequeMixtoCommand request, CancellationToken cancellationToken)
        {
            var prvCode = PagoProveedorRules.Normalize(request.ProveedorCode);
            var proveedor = await _uow.Logistica.Maestros.Proveedores.Query().AsNoTracking()
                .FirstOrDefaultAsync(p => p.Code == prvCode, cancellationToken)
                ?? throw new KeyNotFoundException($"Proveedor {prvCode} no encontrado.");

            var clienteCode = await ChequeMixtoRules.ResolveClienteCodeAsync(_uow, proveedor, cancellationToken);

            for (var attempt = 1; ; attempt++)
            {
                var pago = new PagoProveedor
                {
                    Code = await PagoProveedorRules.NextCodeAsync(_uow, cancellationToken),
                    Estado = EstadoPagoProveedor.Pendiente,
                    Tipo = TipoPagoProveedor.Mixtos,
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
