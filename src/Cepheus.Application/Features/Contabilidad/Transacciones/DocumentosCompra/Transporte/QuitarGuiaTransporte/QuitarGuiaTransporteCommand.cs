using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Transporte.QuitarGuiaTransporte
{
    public record QuitarGuiaTransporteCommand(
        string ComprobantePagoCode,
        string ProveedorCode,
        string NumeroDocumento,
        string GuiaNumber
    ) : IRequest<DocumentoCompraResponse>;
}
