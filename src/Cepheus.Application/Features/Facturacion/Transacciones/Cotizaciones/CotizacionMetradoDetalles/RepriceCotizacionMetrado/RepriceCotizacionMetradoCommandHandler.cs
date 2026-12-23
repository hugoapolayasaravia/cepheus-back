using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.CotizacionMetradoDetalles.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.CotizacionMetradoDetalles.RepriceCotizacionMetrado
{
    public class RepriceCotizacionMetradoCommandHandler : IRequestHandler<RepriceCotizacionMetradoCommand, int>
    {
        private readonly IUnitOfWork _uow;

        public RepriceCotizacionMetradoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> Handle(RepriceCotizacionMetradoCommand request, CancellationToken cancellationToken)
        {
            var negocio = request.NegocioCode.Trim().ToUpperInvariant();
            var code = request.Code.Trim().ToUpperInvariant();

            var cot = await _uow.Facturacion.Transacciones.Cotizaciones.Query().AsNoTracking()
                .Where(c => c.NegocioCode == negocio && c.Year == request.Year && c.Month == request.Month && c.Code == code)
                .Select(c => new { c.Status, c.IsEditable })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException($"Cotización {negocio}/{request.Year}/{request.Month}/{code} no encontrada.");

            if (negocio != "PT")
                throw new InvalidOperationException("El metrado solo aplica al negocio Pretensado (PT).");
            if (cot.Status != EstadoCotizacion.Pendiente || !cot.IsEditable)
                throw new InvalidOperationException("Solo se pueden actualizar precios de una cotización Pendiente y modificable.");

            if (request.Level > 0)
            {
                await CotizacionMetradoMotor.RecalcularNivelAsync(
                    _uow, negocio, request.Year, request.Month, code, request.Level, true, true, cancellationToken);
                return 1;
            }

            await CotizacionMetradoMotor.RecalcularTodosAsync(
                _uow, negocio, request.Year, request.Month, code, true, true, cancellationToken);

            return await _uow.Facturacion.Transacciones.CotizacionesMetradoResumen.Query().AsNoTracking()
                .CountAsync(r => r.NegocioCode == negocio && r.Year == request.Year && r.Month == request.Month && r.Code == code, cancellationToken);
        }
    }
}
