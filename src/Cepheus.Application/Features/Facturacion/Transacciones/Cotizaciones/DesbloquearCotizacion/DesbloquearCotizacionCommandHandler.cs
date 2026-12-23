using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.Cotizaciones.DesbloquearCotizacion
{
    public class DesbloquearCotizacionCommandHandler : IRequestHandler<DesbloquearCotizacionCommand, CotizacionResponse>
    {
        private readonly IUnitOfWork _uow;

        public DesbloquearCotizacionCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CotizacionResponse> Handle(DesbloquearCotizacionCommand request, CancellationToken ct)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var cot = await _uow.Facturacion.Transacciones.Cotizaciones.Query()
                .FirstOrDefaultAsync(c => c.NegocioCode == negocio && c.Year == request.Year
                                       && c.Month == request.Month && c.Code == code, ct)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            if (cot.Status != EstadoCotizacion.Pendiente)
                throw new InvalidOperationException("Solo se puede desbloquear una cotización Pendiente (una Aprobada ya no se modifica).");
            if (cot.IsEditable)
                throw new InvalidOperationException("La cotización ya es modificable.");

            cot.IsEditable = true;
            cot.IsPrinted = false;
            await _uow.SaveChangesAsync(ct);
            return CotizacionMapper.Map(cot);
        }
    }
}
