using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.CargarDatosDetraccionVenta
{
    public class CargarDatosDetraccionVentaCommandHandler : IRequestHandler<CargarDatosDetraccionVentaCommand, DetraccionVentaResponse>
    {
        private readonly IUnitOfWork _uow;

        public CargarDatosDetraccionVentaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DetraccionVentaResponse> Handle(CargarDatosDetraccionVentaCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            await _uow.ExecuteInTransactionAsync(async ct =>
            {
                var d = await DetraccionVentaRules.GetTrackedAsync(_uow, year, lot, ct);
                DetraccionVentaRules.EnsurePendiente(d, "cargar datos en");

                // Se borran las líneas actuales antes de generar las nuevas: el índice único por comprobante
                // exige que las líneas viejas ya no existan cuando se insertan las nuevas.
                foreach (var old in d.Documents.ToList())
                {
                    _uow.Facturacion.Transacciones.DetraccionesVentaDocumentos.Remove(old);
                }

                d.Documents.Clear();
                await _uow.SaveChangesAsync(ct);

                await DetraccionVentaRules.LoadDocumentsAsync(_uow, d, ct);

                try
                {
                    await _uow.SaveChangesAsync(ct);
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw DetraccionVentaRules.Concurrency();
                }

                return true;
            }, System.Data.IsolationLevel.ReadCommitted, cancellationToken);

            return (await DetraccionVentaMapper.LoadAsync(_uow, year, lot, cancellationToken))!;
        }
    }
}
