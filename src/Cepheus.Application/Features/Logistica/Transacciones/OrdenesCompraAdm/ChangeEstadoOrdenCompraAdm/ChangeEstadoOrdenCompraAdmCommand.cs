// Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdministracion/ChangeEstadoOrdenCompraAdministracion/ChangeEstadoOrdenCompraAdministracionCommand.cs
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.ChangeEstadoOrdenCompraAdm
{
    public record ChangeEstadoOrdenCompraAdmCommand(
        string Code,
        string NuevoEstado,
        // «Aprobación por usuario» (legacy): quien aprueba o devuelve a Pendiente puede identificarse con login y clave.
        // Sin credenciales se usa el usuario de la sesión.
        string? AprobadorLogin = null,
        string? AprobadorClave = null)
        : IRequest<OrdenCompraAdmResponse>;
}
