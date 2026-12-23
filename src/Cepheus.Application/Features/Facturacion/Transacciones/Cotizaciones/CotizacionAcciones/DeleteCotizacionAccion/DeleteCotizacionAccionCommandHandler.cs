using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionAcciones.DeleteCotizacionAccion
{
    public class DeleteCotizacionAccionCommandHandler : IRequestHandler<DeleteCotizacionAccionCommand>
    {
        private readonly IUnitOfWork _uow;

        public DeleteCotizacionAccionCommandHandler(IUnitOfWork uow) => _uow = uow;

        public async Task Handle(DeleteCotizacionAccionCommand request, CancellationToken cancellationToken)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var accion = await _uow.Facturacion.Transacciones.CotizacionesAcciones.Query()
                .FirstOrDefaultAsync(a => a.NegocioCode == negocio && a.Year == request.Year
                                       && a.Month == request.Month && a.Code == code
                                       && a.Sequence == request.Sequence, cancellationToken)
                ?? throw new KeyNotFoundException(
                    $"Acción {request.Sequence} de la cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            _uow.Facturacion.Transacciones.CotizacionesAcciones.Remove(accion);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
