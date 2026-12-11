using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.DocumentoCompraAsiento.GenerarAsientoDocumentoCompra
{
    /// <summary>Año (4 dígitos) y mes (01-12) del asiento de provisión.</summary>
    public record GenerarAsientoDocumentoCompraCommand(
        string ComprobantePagoCode, string ProveedorCode, string NumeroDocumento, string Anio, string Mes)
        : IRequest<DocumentoCompraAsientoResponse>;
}
