using Cepheus.Application.Comun.Helpers;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.CreateDetraccionVenta
{
    public class CreateDetraccionVentaCommandHandler : IRequestHandler<CreateDetraccionVentaCommand, DetraccionVentaResponse>
    {
        private const int MaxAttempts = 3;

        private readonly IUnitOfWork _uow;

        public CreateDetraccionVentaCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DetraccionVentaResponse> Handle(CreateDetraccionVentaCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);

            for (var attempt = 1; ; attempt++)
            {
                var lot = await SequentialCodeGenerator.NextAsync(
                    _uow.Facturacion.Transacciones.DetraccionesVenta.Query()
                        .Where(d => d.Year == year)
                        .Select(d => d.LotNumber),
                    length: DetraccionVentaRules.LotLength,
                    entityLabel: "Detracciones de venta del año",
                    cancellationToken);

                var detraccion = new DetraccionVenta
                {
                    Year = year,
                    LotNumber = lot,
                    StartDate = request.StartDate.Date,
                    EndDate = request.EndDate.Date,
                    ProcessDate = DateTime.UtcNow.AddHours(-5).Date,
                    Series1 = DetraccionVentaRules.NormalizeSerie(request.Series1),
                    Series2 = DetraccionVentaRules.NormalizeSerie(request.Series2),
                    Percentage = DetraccionVentaRules.DefaultPercentage,
                    Status = EstadoDetraccionVenta.Pendiente
                };

                if (request.GenerateDocuments)
                {
                    await DetraccionVentaRules.LoadDocumentsAsync(_uow, detraccion, cancellationToken);
                }

                await _uow.Facturacion.Transacciones.DetraccionesVenta.AddAsync(detraccion, cancellationToken);

                try
                {
                    await _uow.SaveChangesAsync(cancellationToken);
                }
                catch (DbUpdateException) when (attempt < MaxAttempts)
                {
                    // Otro usuario tomó el mismo lote o las mismas facturas: se vuelve a generar.
                    _uow.ClearTracking();
                    continue;
                }

                _uow.ClearTracking();
                return (await DetraccionVentaMapper.LoadAsync(_uow, year, lot, cancellationToken))!;
            }
        }
    }
}
