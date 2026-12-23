using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common
{
    /// <summary>
    /// Alta de acciones automáticas (legacy: "ENVIAR CORREO", "APROBACION AUTOMATICA", "LLAMAR AL CLIENTE").
    /// No guarda: el que llama decide cuándo hacer SaveChanges para que quede en la misma transacción.
    /// </summary>
    internal static class CotizacionAccionRegistrar
    {
        public const string EnviarCorreo = "ENVIAR CORREO";
        public const string AprobacionAutomatica = "APROBACION AUTOMATICA";
        public const string LlamarAlCliente = "LLAMAR AL CLIENTE";

        public static async Task AgregarAsync(
            IUnitOfWork uow, ICurrentUserService user,
            string negocio, string year, string month, string code,
            string descripcion, CancellationToken ct,
            EstadoAccionCotizacion estado = EstadoAccionCotizacion.Generada)
        {
            await uow.Facturacion.Transacciones.CotizacionesAcciones.AddAsync(new CotizacionAccion
            {
                NegocioCode = negocio,
                Year = year,
                Month = month,
                Code = code,
                Description = descripcion,
                ActionDate = DateTime.Now,
                UserLogin = user.Login ?? user.Email ?? "SISTEMA",
                Status = estado
            }, ct);
        }
    }
}
