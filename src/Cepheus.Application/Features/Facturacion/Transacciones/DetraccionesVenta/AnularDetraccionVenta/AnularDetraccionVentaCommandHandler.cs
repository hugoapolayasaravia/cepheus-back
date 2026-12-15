using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.AnularDetraccionVenta
{
    public class AnularDetraccionVentaCommandHandler : IRequestHandler<AnularDetraccionVentaCommand, Unit>
    {
        private readonly IUnitOfWork _uow;

        public AnularDetraccionVentaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Unit> Handle(AnularDetraccionVentaCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            var d = await DetraccionVentaRules.GetTrackedAsync(_uow, year, lot, cancellationToken);

            if (d.Status == EstadoDetraccionVenta.Anulado)
            {
                throw new InvalidOperationException($"El lote {year}-{lot} ya está anulado.");
            }

            if (d.Status != EstadoDetraccionVenta.Pendiente)
            {
                throw new InvalidOperationException($"El lote {year}-{lot} ya fue procesado: no se puede anular.");
            }

            foreach (var line in d.Documents.ToList())
            {
                _uow.Facturacion.Transacciones.DetraccionesVentaDocumentos.Remove(line);
            }

            d.Documents.Clear();
            d.DocumentCount = 0;
            d.TotalSol = 0m;
            d.Status = EstadoDetraccionVenta.Anulado;

            try
            {
                await _uow.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw DetraccionVentaRules.Concurrency();
            }

            return Unit.Value;
        }
    }
}
