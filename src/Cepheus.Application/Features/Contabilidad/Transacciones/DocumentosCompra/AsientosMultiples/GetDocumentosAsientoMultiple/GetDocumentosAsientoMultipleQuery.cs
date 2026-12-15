using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.GetDocumentosAsientoMultiple
{
    /// <summary>
    /// Documentos sin asiento de provisión con total mayor a 0 emitidos entre las fechas, opcionalmente de un
    /// proveedor (legacy: co_asientos_multiples).
    /// </summary>
    public record GetDocumentosAsientoMultipleQuery(DateTime Desde, DateTime Hasta, string? ProveedorCode)
        : IRequest<List<DocumentoAsientoMultipleResponse>>;
}
