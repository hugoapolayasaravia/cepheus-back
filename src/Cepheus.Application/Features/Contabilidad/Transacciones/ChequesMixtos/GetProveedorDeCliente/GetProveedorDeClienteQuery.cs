using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.ChequesMixtos.GetProveedorDeCliente
{
    public record GetProveedorDeClienteQuery(string ClienteCode) : IRequest<ProveedorDeClienteResponse>;

    public class ProveedorDeClienteResponse
    {
        public string ClienteCode { get; set; } = default!;
        public string ClienteName { get; set; } = default!;
        public string Ruc { get; set; } = default!;
        public string? ProveedorCode { get; set; }
        public string? ProveedorName { get; set; }
    }

    /// <summary>Legacy dw_1 itemchanged codigo_cli: datos del cliente y del proveedor que tiene su mismo RUC (si existe).</summary>
    public class GetProveedorDeClienteQueryHandler : IRequestHandler<GetProveedorDeClienteQuery, ProveedorDeClienteResponse>
    {
        private readonly IUnitOfWork _uow;

        public GetProveedorDeClienteQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ProveedorDeClienteResponse> Handle(GetProveedorDeClienteQuery request, CancellationToken cancellationToken)
        {
            var code = request.ClienteCode.Trim().ToUpperInvariant();
            var cliente = await _uow.Facturacion.Maestros.Clientes.Query().AsNoTracking()
                .FirstOrDefaultAsync(c => c.Code == code, cancellationToken)
                ?? throw new KeyNotFoundException($"Cliente {code} no encontrado.");

            var proveedor = await ChequeMixtoRules.ResolveProveedorDeClienteAsync(_uow, code, cancellationToken);

            return new ProveedorDeClienteResponse
            {
                ClienteCode = cliente.Code,
                ClienteName = cliente.Name ?? string.Empty,
                Ruc = cliente.DocumentNumber?.Trim() ?? string.Empty,
                ProveedorCode = proveedor?.Code,
                ProveedorName = proveedor?.LegalName
            };
        }
    }
}
