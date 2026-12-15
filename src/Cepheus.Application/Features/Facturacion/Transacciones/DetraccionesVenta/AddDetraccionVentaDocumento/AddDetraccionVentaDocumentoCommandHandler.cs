using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.AddDetraccionVentaDocumento
{
    public class AddDetraccionVentaDocumentoCommandHandler : IRequestHandler<AddDetraccionVentaDocumentoCommand, DetraccionVentaResponse>
    {
        private readonly IUnitOfWork _uow;

        public AddDetraccionVentaDocumentoCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DetraccionVentaResponse> Handle(AddDetraccionVentaDocumentoCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);
            var number = request.DocumentNumber.Trim();

            var d = await DetraccionVentaRules.GetTrackedAsync(_uow, year, lot, cancellationToken);
            DetraccionVentaRules.EnsurePendiente(d, "agregar facturas a");

            var factura = await _uow.Facturacion.Transacciones.ComprobantesVenta.Query().AsNoTracking()
                .Where(c => c.TypeCode == DetraccionVentaRules.FacturaType && c.Number == number)
                .Select(c => new { c.PlantCode, c.Number, c.ClienteCode, Ruc = c.Cliente.DocumentNumber, c.TotalSoles, c.Status })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException($"No existe la factura {number}.");

            if (factura.Status == EstadoComprobanteVenta.Anulado)
            {
                throw new InvalidOperationException($"La factura {number} está anulada.");
            }

            var enLote = await _uow.Facturacion.Transacciones.DetraccionesVentaDocumentos.Query().AsNoTracking()
                .Where(x => x.TypeCode == DetraccionVentaRules.FacturaType && x.DocumentNumber == number)
                .Select(x => new { x.Year, x.LotNumber })
                .FirstOrDefaultAsync(cancellationToken);

            if (enLote is not null)
            {
                throw new InvalidOperationException(
                    $"La factura {number} ya está en el lote {enLote.Year}-{enLote.LotNumber}.");
            }

            var line = d.Documents.Count == 0 ? 1 : d.Documents.Max(x => x.Line) + 1;

            d.Documents.Add(new DetraccionVentaDocumento
            {
                Year = year,
                LotNumber = lot,
                Line = line,
                PlantCode = factura.PlantCode,
                ClienteCode = factura.ClienteCode,
                Ruc = (factura.Ruc ?? string.Empty).Trim(),
                TypeCode = DetraccionVentaRules.FacturaType,
                DocumentNumber = factura.Number,
                Amount = request.Amount ?? DetraccionVentaRules.Detraction(factura.TotalSoles, d.Percentage)
            });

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
