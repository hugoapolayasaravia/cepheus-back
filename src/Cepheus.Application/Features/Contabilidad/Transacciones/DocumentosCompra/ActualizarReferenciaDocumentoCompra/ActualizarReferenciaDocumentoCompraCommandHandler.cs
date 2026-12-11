using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarReferenciaDocumentoCompra
{
    public class ActualizarReferenciaDocumentoCompraCommandHandler : IRequestHandler<ActualizarReferenciaDocumentoCompraCommand, Unit>
    {
        private const string NotaDebito = "08";
        private readonly IUnitOfWork _uow;

        public ActualizarReferenciaDocumentoCompraCommandHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<Unit> Handle(ActualizarReferenciaDocumentoCompraCommand r, CancellationToken ct)
        {
            var tipo = r.ComprobantePagoCode.Trim().ToUpperInvariant();
            var prv = r.ProveedorCode.Trim();
            var num = r.NumeroDocumento.Trim();

            var doc = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .FirstOrDefaultAsync(d => d.ComprobantePagoCode == tipo && d.ProveedorCode == prv && d.NumeroDocumento == num, ct)
                ?? throw new KeyNotFoundException($"Documento {tipo} {num} del proveedor {prv} no encontrado.");

            if (doc.ComprobantePagoCode != NotaDebito)
            {
                throw new InvalidOperationException("Registro no puede ser modificado ... No es una Nota de Débito ...");
            }

            doc.DocumentoOrigenComprobantePagoCode = r.DocumentoOrigenComprobantePagoCode.Trim().ToUpperInvariant();
            doc.DocumentoOrigenNumero = r.DocumentoOrigenNumero.Trim();
            await _uow.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
