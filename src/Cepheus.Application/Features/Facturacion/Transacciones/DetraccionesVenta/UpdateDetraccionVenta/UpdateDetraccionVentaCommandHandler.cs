using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.UpdateDetraccionVenta
{
    public class UpdateDetraccionVentaCommandHandler : IRequestHandler<UpdateDetraccionVentaCommand, DetraccionVentaResponse>
    {
        private readonly IUnitOfWork _uow;

        public UpdateDetraccionVentaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DetraccionVentaResponse> Handle(UpdateDetraccionVentaCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            var d = await DetraccionVentaRules.GetTrackedAsync(_uow, year, lot, cancellationToken);
            DetraccionVentaRules.EnsurePendiente(d, "modificar");

            d.StartDate = request.StartDate.Date;
            d.EndDate = request.EndDate.Date;
            d.Series1 = DetraccionVentaRules.NormalizeSerie(request.Series1);
            d.Series2 = DetraccionVentaRules.NormalizeSerie(request.Series2);

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw DetraccionVentaRules.Concurrency();
            }

            _uow.ClearTracking();
            return (await DetraccionVentaMapper.LoadAsync(_uow, year, lot, cancellationToken))!;
        }
    }
}
