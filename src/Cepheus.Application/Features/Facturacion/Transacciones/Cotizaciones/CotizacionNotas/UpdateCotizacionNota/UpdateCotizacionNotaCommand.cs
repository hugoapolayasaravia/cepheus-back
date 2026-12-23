using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionNotas.UpdateCotizacionNota
{
    public record UpdateCotizacionNotaCommand(
        string NegocioCode, string Year, string Month, string Code, int Sequence,
        string Description, OpcionNotaCotizacion Option, byte[] RowVersion
    ) : IRequest<CotizacionNotaResponse>;
}
