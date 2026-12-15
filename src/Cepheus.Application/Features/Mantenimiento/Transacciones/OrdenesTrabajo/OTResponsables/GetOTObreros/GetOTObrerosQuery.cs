using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.Common;
using MediatR;

namespace Cepheus.Application.Features.Mantenimiento.Transacciones.OrdenesTrabajo.OTResponsables.GetOTObreros
{
    /// <summary>Ayuda de búsqueda del personal de la OT: solo trabajadores OBREROS, con su básico de RRHH.</summary>
    public record GetOTObrerosQuery(string? Search, int PageNumber = 1, int PageSize = 8) : IRequest<PagedResult<OTObreroResponse>>;

    public record GetOTObreroByCodeQuery(string Code) : IRequest<OTObreroResponse?>;
}
