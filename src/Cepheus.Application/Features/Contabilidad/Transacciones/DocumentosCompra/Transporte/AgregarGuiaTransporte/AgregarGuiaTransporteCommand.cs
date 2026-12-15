using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.AgregarGuiaTransporte
{
    public record AgregarGuiaTransporteCommand(
        string ComprobantePagoCode,
        string ProveedorCode,
        string NumeroDocumento,
        string GuiaNumber
    ) : IRequest<DocumentoCompraResponse>;
}
