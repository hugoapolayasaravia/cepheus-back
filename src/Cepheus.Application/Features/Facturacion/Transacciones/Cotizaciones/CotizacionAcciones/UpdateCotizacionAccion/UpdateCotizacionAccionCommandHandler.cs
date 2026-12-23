using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.UpdateCotizacionAccion
{
    public class UpdateCotizacionAccionCommandHandler
        : IRequestHandler<UpdateCotizacionAccionCommand, CotizacionAccionResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _user;

        public UpdateCotizacionAccionCommandHandler(IUnitOfWork uow, ICurrentUserService user)
        {
            _uow = uow;
            _user = user;
        }

        public async Task<CotizacionAccionResponse> Handle(
            UpdateCotizacionAccionCommand request, CancellationToken cancellationToken)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var current = await _uow.Facturacion.Transacciones.CotizacionesAcciones.Query()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.NegocioCode == negocio && a.Year == request.Year
                                       && a.Month == request.Month && a.Code == code
                                       && a.Sequence == request.Sequence, cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"Acción {request.Sequence} de la cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            var cambiaATerminada = request.Status == EstadoAccionCotizacion.Terminada
                                   && current.Status != EstadoAccionCotizacion.Terminada;

            var accion = new CotizacionAccion
            {
                NegocioCode = current.NegocioCode,
                Year = current.Year,
                Month = current.Month,
                Code = current.Code,
                Sequence = current.Sequence,
                Description = request.Description.Trim(),
                ActionDate = current.ActionDate,
                UserLogin = current.UserLogin,
                Status = request.Status,
                CreatedAt = current.CreatedAt,
                CreatedBy = current.CreatedBy,
                RowVersion = request.RowVersion
            };

            _uow.Facturacion.Transacciones.CotizacionesAcciones.Update(accion);

            // Legacy (w_reg_acciones_cotizaciones): al terminar la PRIMERA acción de la cotización
            // se genera automáticamente la acción "LLAMAR AL CLIENTE" para el siguiente seguimiento.
            if (cambiaATerminada)
            {
                var esLaPrimera = !await _uow.Facturacion.Transacciones.CotizacionesAcciones.Query()
                    .AnyAsync(a => a.NegocioCode == negocio && a.Year == request.Year && a.Month == request.Month
                                && a.Code == code && a.Sequence < current.Sequence, cancellationToken);

                if (esLaPrimera)
                {
                    await CotizacionAccionRegistrar.AgregarAsync(
                        _uow, _user, negocio, request.Year, request.Month, code,
                        CotizacionAccionRegistrar.LlamarAlCliente, cancellationToken);
                }
            }

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new InvalidOperationException(
                    "La acción fue modificada por otro proceso. Recargue los datos e intente nuevamente.");
            }

            return CotizacionAccionResponse.Map(accion);
        }
    }
}
