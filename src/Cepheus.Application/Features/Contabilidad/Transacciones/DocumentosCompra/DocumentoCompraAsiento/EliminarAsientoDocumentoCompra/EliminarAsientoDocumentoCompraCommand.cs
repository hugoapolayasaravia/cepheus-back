using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.EliminarAsientoDocumentoCompra
{
    public record EliminarAsientoDocumentoCompraCommand(string ComprobantePagoCode, string ProveedorCode, string NumeroDocumento)
        : IRequest<DocumentoCompraAsientoResponse>;
}
