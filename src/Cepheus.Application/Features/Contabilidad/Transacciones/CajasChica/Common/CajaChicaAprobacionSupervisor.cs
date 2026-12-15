using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Transacciones.CajasChica.Common
{
    public record AprobacionSupervisorResponse(bool RequiereClave, string SupervisorLogin, string SupervisorNombre);

    /// <summary>
    /// Autorización del supervisor (legacy: uf_glb_aprobacion / w_glb_aprobaciones).
    ///   - El usuario sin supervisor asignado no puede continuar: «Usuario no tiene asignado Supervisor Aprobador».
    ///   - Si el usuario es su propio supervisor se aprueba solo.
    ///   - En otro caso el supervisor digita su clave y debe coincidir con la suya.
    /// </summary>
    public static class CajaChicaAprobacionSupervisor
    {
        private sealed record Datos(int UserId, bool SupervisorActivo, int SupervisorId, string SupervisorLogin, string SupervisorNombre, string SupervisorHash);

        private static async Task<Datos> CargarAsync(IUnitOfWork uow, ICurrentUserService currentUser, CancellationToken ct)
        {
            if (currentUser.UserId is not { } userId)
            {
                throw new InvalidOperationException("No se pudo identificar al usuario autenticado.");
            }

            var datos = await uow.Administracion.Users.Query()
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new
                {
                    u.SupervisorId,
                    Activo = u.Supervisor != null && u.Supervisor.IsActive,
                    Login = u.Supervisor != null ? u.Supervisor.Login : null,
                    Nombre = u.Supervisor != null ? (u.Supervisor.FirstName + " " + u.Supervisor.LastName).Trim() : null,
                    Hash = u.Supervisor != null ? u.Supervisor.PasswordHash : null
                })
                .FirstOrDefaultAsync(ct)
                ?? throw new InvalidOperationException("No se pudo identificar al usuario autenticado.");

            if (datos.SupervisorId is null)
            {
                throw new InvalidOperationException("Usuario no tiene asignado Supervisor Aprobador.");
            }

            return new Datos(userId, datos.Activo, datos.SupervisorId.Value, datos.Login ?? string.Empty, datos.Nombre ?? string.Empty, datos.Hash ?? string.Empty);
        }

        public static async Task<AprobacionSupervisorResponse> ConsultarAsync(
            IUnitOfWork uow, ICurrentUserService currentUser, CancellationToken ct)
        {
            var d = await CargarAsync(uow, currentUser, ct);
            return new AprobacionSupervisorResponse(d.SupervisorId != d.UserId, d.SupervisorLogin, d.SupervisorNombre);
        }

        public static async Task ValidarAsync(
            IUnitOfWork uow, ICurrentUserService currentUser, IPasswordHasher hasher, string? clave, CancellationToken ct)
        {
            var d = await CargarAsync(uow, currentUser, ct);

            if (d.SupervisorId == d.UserId)
            {
                return;
            }

            if (!d.SupervisorActivo)
            {
                throw new InvalidOperationException("El supervisor aprobador se encuentra inactivo.");
            }

            if (string.IsNullOrEmpty(clave) || !hasher.Verify(clave, d.SupervisorHash))
            {
                throw new InvalidOperationException("Password no valido ó incorrecto");
            }
        }
    }
}
