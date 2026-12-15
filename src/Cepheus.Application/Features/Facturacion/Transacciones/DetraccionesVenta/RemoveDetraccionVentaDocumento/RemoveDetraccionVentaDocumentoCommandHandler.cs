using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.RemoveDetraccionVentaDocumento
{
    public class RemoveDetraccionVentaDocumentoCommandHandler : IRequestHandler<RemoveDetraccionVentaDocumentoCommand, DetraccionVentaResponse>
    {
        private readonly IUnitOfWork _uow;

        public RemoveDetraccionVentaDocumentoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DetraccionVentaResponse> Handle(RemoveDetraccionVentaDocumentoCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            var d = await DetraccionVentaRules.GetTrackedAsync(_uow, year, lot, cancellationToken);
            DetraccionVentaRules.EnsurePendiente(d, "quitar facturas de");

            var line = d.Documents.FirstOrDefault(x => x.Line == request.Line)
                ?? throw new KeyNotFoundException($"El lote {year}-{lot} no tiene la línea {request.Line}.");

            d.Documents.Remove(line);
            _uow.Facturacion.Transacciones.DetraccionesVentaDocumentos.Remove(line);
            DetraccionVentaRules.Recalculate(d);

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
