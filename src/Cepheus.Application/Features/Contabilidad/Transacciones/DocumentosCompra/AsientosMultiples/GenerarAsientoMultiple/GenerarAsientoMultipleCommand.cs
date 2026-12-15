using Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.DocumentosCompra.AsientosMultiples.GenerarAsientoMultiple
{
    public record DocumentoCompraClave(string ComprobantePagoCode, string ProveedorCode, string NumeroDocumento);

    public record GenerarAsientoMultipleCommand(string Anio, string Mes, List<DocumentoCompraClave> Documentos)
        : IRequest<AsientoMultipleResponse>;
}
