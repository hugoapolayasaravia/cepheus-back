using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.GenerarAsientoDocumentoCompra
{
    public class GenerarAsientoDocumentoCompraCommandHandler : IRequestHandler<GenerarAsientoDocumentoCompraCommand, DocumentoCompraAsientoResponse>
    {
        private readonly IUnitOfWork _uow;

        public GenerarAsientoDocumentoCompraCommandHandler(IUnitOfWork uow) => _uow = uow;

        public Task<DocumentoCompraAsientoResponse> Handle(GenerarAsientoDocumentoCompraCommand r, CancellationToken ct)
            => AsientoDocumentoCompraGenerator.GenerateAsync(
                _uow, r.ComprobantePagoCode.Trim().ToUpperInvariant(), r.ProveedorCode.Trim(), r.NumeroDocumento.Trim(), r.Anio, r.Mes, ct);
    }
}
