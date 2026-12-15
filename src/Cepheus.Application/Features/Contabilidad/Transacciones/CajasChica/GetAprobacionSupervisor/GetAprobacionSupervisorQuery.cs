using Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.Common;
using MediatR;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.GetAprobacionSupervisor
{
    /// <summary>Indica si «Genera documentos» pide la clave del supervisor del usuario actual (o si lo bloquea por no tener supervisor).</summary>
    public record GetAprobacionSupervisorQuery : IRequest<AprobacionSupervisorResponse>;
}
