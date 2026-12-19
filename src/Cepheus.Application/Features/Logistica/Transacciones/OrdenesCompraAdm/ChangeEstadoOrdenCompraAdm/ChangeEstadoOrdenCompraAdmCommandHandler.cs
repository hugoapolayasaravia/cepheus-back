// Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdministracion/ChangeEstadoOrdenCompraAdministracion/ChangeEstadoOrdenCompraAdministracionCommandHandler.cs
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Logistica.Transacciones.Aprobaciones.Common;
using Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.Common;
using Cepheus.Domain.Logistica.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Logistica.Transacciones.OrdenesCompraAdm.ChangeEstadoOrdenCompraAdm
{
    public class ChangeEstadoOrdenCompraAdmCommandHandler
        : IRequestHandler<ChangeEstadoOrdenCompraAdmCommand, OrdenCompraAdmResponse>
    {
        // Legacy: solo se anula una orden Pendiente (una Aprobada primero se devuelve a Pendiente).
        private static readonly Dictionary<EstadoOrdenCompraAdministracion, EstadoOrdenCompraAdministracion[]> ValidTransitions = new()
        {
            [EstadoOrdenCompraAdministracion.Pendiente] = new[] { EstadoOrdenCompraAdministracion.Aprobado, EstadoOrdenCompraAdministracion.Anulado },
            [EstadoOrdenCompraAdministracion.Aprobado] = new[] { EstadoOrdenCompraAdministracion.Pendiente, EstadoOrdenCompraAdministracion.Cerrado },
            [EstadoOrdenCompraAdministracion.Cerrado] = Array.Empty<EstadoOrdenCompraAdministracion>(),
            [EstadoOrdenCompraAdministracion.Anulado] = Array.Empty<EstadoOrdenCompraAdministracion>()
        };

        private readonly IUnitOfWork _uow;
        private readonly IAprobacionService _aprobacion;

        public ChangeEstadoOrdenCompraAdmCommandHandler(IUnitOfWork uow, IAprobacionService aprobacion)
        {
            _uow = uow;
            _aprobacion = aprobacion;
        }

        public async Task<OrdenCompraAdmResponse> Handle(
            ChangeEstadoOrdenCompraAdmCommand request, CancellationToken cancellationToken)
        {
            var code = request.Code.Trim().ToUpperInvariant();

            if (!System.Enum.TryParse<EstadoOrdenCompraAdministracion>(request.NuevoEstado, true, out var nuevoEstado)
                || !System.Enum.IsDefined(nuevoEstado))
            {
                throw new ArgumentException($"Estado '{request.NuevoEstado}' no es válido.");
            }

            var orden = await _uow.Logistica.Transacciones.OrdenesCompraAdministracion.Query()
                .Include(o => o.Detalles)
                .FirstOrDefaultAsync(o => o.Code == code, cancellationToken);

            if (orden is null)
            {
                throw new KeyNotFoundException($"Orden de Compra de Administración {code} no encontrada.");
            }

            if (!ValidTransitions[orden.Estado].Contains(nuevoEstado))
            {
                throw new InvalidOperationException(
                    $"No se puede pasar de '{orden.Estado}' a '{nuevoEstado}'. " +
                    (ValidTransitions[orden.Estado].Length > 0
                        ? $"Transiciones válidas: {string.Join(", ", ValidTransitions[orden.Estado])}."
                        : "El estado es final."));
            }

            if (nuevoEstado == EstadoOrdenCompraAdministracion.Aprobado)
            {
                // Regla única de aprobación (nivel asignado + límites diario/mensual), evaluada para quien se
                // identificó con login y clave (sin credenciales: el usuario de la sesión).
                var aprobador = await _aprobacion.ValidarAprobadorAsync(
                    DocumentoDe(orden), request.AprobadorLogin, request.AprobadorClave, cancellationToken);

                orden.AprobadoPor = aprobador.Login;
                orden.FechaAprobacion = DateTime.Now;
            }
            else if (orden.Estado == EstadoOrdenCompraAdministracion.Aprobado
                     && nuevoEstado == EstadoOrdenCompraAdministracion.Pendiente)
            {
                await DevolverAPendienteAsync(orden, request, cancellationToken);
            }

            if (nuevoEstado == EstadoOrdenCompraAdministracion.Anulado)
            {
                await AsegurarSinDocumentosAsync(orden, "anular", cancellationToken);
            }

            orden.Estado = nuevoEstado;

            await _uow.SaveChangesAsync(cancellationToken);

            return OrdenCompraAdmMapper.Map(orden);
        }

        /// <summary>
        /// Legacy (w_aprobar_ocompra): la orden Aprobada se puede volver a Pendiente solo si nadie la usó.
        /// Solo lo hace quien la aprobó; si se aprobó sola por monto, cualquiera que pueda aprobarla.
        /// </summary>
        private async Task DevolverAPendienteAsync(
            Domain.Logistica.Transacciones.OrdenCompraAdministracion orden,
            ChangeEstadoOrdenCompraAdmCommand request,
            CancellationToken cancellationToken)
        {
            await AsegurarSinDocumentosAsync(orden, "volver a Pendiente", cancellationToken);

            if (orden.Detalles.Any(d => d.CantidadEntregada > 0))
            {
                throw new InvalidOperationException(
                    "La Orden de Compra de Administración tiene entregas, no se puede volver a Pendiente.");
            }

            if (string.Equals(orden.AprobadoPor, OrdenCompraAdmRules.AprobadoAutomaticamente, StringComparison.Ordinal))
            {
                await _aprobacion.ValidarAprobadorAsync(
                    DocumentoDe(orden), request.AprobadorLogin, request.AprobadorClave, cancellationToken);
            }
            else
            {
                var identificado = await _aprobacion.VerificarCredencialesAsync(
                    request.AprobadorLogin, request.AprobadorClave, cancellationToken);

                if (!string.Equals(orden.AprobadoPor, identificado.Login, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        $"Usuario es diferente al que aprobó la transacción. Solo el usuario {orden.AprobadoPor} puede volverla a Pendiente.");
                }
            }

            orden.AprobadoPor = null;
            orden.FechaAprobacion = null;
        }

        private async Task AsegurarSinDocumentosAsync(
            Domain.Logistica.Transacciones.OrdenCompraAdministracion orden,
            string accion,
            CancellationToken cancellationToken)
        {
            var conDocumentos = await _uow.Contabilidad.Transacciones.DocumentosCompra.Query()
                .AsNoTracking()
                .AnyAsync(d => d.OrdenCompraAdministracionCode == orden.Code, cancellationToken);

            if (conDocumentos)
            {
                throw new InvalidOperationException(
                    $"La Orden de Compra de Administración {orden.Code} ya tiene documentos de compra registrados, no se puede {accion}.");
            }
        }

        private static DocumentoAprobable DocumentoDe(Domain.Logistica.Transacciones.OrdenCompraAdministracion orden) =>
            new(
                OrdenCompraAdmRules.TipoTransaccionOCA,
                OrdenCompraAdmRules.PlantaAprobacion,
                orden.Code,
                orden.UnidadNegocioCode,
                orden.MonedaCode,
                orden.TotalCompra);
    }
}
