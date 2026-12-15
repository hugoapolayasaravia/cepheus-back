using System.Globalization;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GenerarCorrelativosDetraccionVenta
{
    public class GenerarCorrelativosDetraccionVentaCommandHandler
        : IRequestHandler<GenerarCorrelativosDetraccionVentaCommand, DetraccionVentaResponse>
    {
        private readonly IUnitOfWork _uow;

        public GenerarCorrelativosDetraccionVentaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DetraccionVentaResponse> Handle(
            GenerarCorrelativosDetraccionVentaCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            if (!long.TryParse(request.FirstDocument.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var next))
            {
                throw new InvalidOperationException("El primer documento debe ser numérico.");
            }

            await _uow.ExecuteInTransactionAsync(async ct =>
            {
                var d = await DetraccionVentaRules.GetTrackedAsync(_uow, year, lot, ct);

                // Legacy: solo con el lote Procesado (el archivo de texto ya se generó).
                if (d.Status != EstadoDetraccionVenta.Procesado)
                {
                    throw new InvalidOperationException(
                        $"El lote {year}-{lot} está {d.Status}: los correlativos se crean con el lote Procesado.");
                }

                var lines = d.Documents.OrderBy(x => x.Line).ToList();
                var numbers = lines.Select(x => x.DocumentNumber).ToList();

                var facturas = await _uow.Facturacion.Transacciones.ComprobantesVenta.Query()
                    .Where(c => c.TypeCode == DetraccionVentaRules.FacturaType && numbers.Contains(c.Number))
                    .ToListAsync(ct);

                d.PaymentDate = request.PaymentDate.Date;

                foreach (var line in lines)
                {
                    var factura = facturas.FirstOrDefault(c => c.Number == line.DocumentNumber)
                        ?? throw new KeyNotFoundException($"No existe la factura {line.DocumentNumber}.");

                    var documento = next.ToString(CultureInfo.InvariantCulture);

                    if (documento.Length > 10)
                    {
                        throw new InvalidOperationException("El correlativo excede los 10 dígitos del documento de banco.");
                    }

                    // Igual que el legacy: 10 caracteres alineados a la derecha.
                    factura.DetractionDocument = documento.PadLeft(10, ' ');
                    factura.DetractionAmount = line.Amount;
                    next++;
                }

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
