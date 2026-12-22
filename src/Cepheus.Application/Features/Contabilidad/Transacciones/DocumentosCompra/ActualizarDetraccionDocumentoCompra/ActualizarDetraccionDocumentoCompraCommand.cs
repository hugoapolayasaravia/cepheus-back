using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.ActualizarDetraccionDocumentoCompra
{
    /// <summary>
    /// Legacy (botón Detracción, permiso 'O'): datos de la detracción del documento, editables aun con asiento generado.
    /// TipoBien y TipoOperacion van juntos (o ambos vacíos).
    /// </summary>
    public record ActualizarDetraccionDocumentoCompraCommand(
        string ComprobantePagoCode,
        string ProveedorCode,
        string NumeroDocumento,
        string? TipoBienCode,
        string? TipoOperacionCode,
        string? NumeroDetraccion,
        DateTime? FechaEmisionDetraccion,
        decimal MontoDetraccionSol
    ) : IRequest<DocumentoCompraResponse>;
}
