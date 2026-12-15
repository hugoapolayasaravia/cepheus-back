using System.Text;
using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using Cepheus.Domain.Facturacion.Enum;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.GenerarArchivoDetraccionVenta
{
    public class GenerarArchivoDetraccionVentaCommandHandler
        : IRequestHandler<GenerarArchivoDetraccionVentaCommand, ExportFileResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly IDetraccionSettings _settings;

        public GenerarArchivoDetraccionVentaCommandHandler(IUnitOfWork uow, IDetraccionSettings settings)
        {
            _uow = uow;
            _settings = settings;
        }

        public async Task<ExportFileResponse> Handle(
            GenerarArchivoDetraccionVentaCommand request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            var d = await DetraccionVentaRules.GetTrackedAsync(_uow, year, lot, cancellationToken);

            if (d.Status == EstadoDetraccionVenta.Anulado)
            {
                throw new InvalidOperationException($"El lote {year}-{lot} está anulado.");
            }

            if (d.Documents.Count == 0)
            {
                throw new InvalidOperationException("No existe detalle de detracción: cargue las facturas del lote primero.");
            }

            var documents = d.Documents
                .OrderBy(x => x.Line)
                .Select(x => (x.DocumentNumber, x.Ruc.Trim(), x.Amount))
                .ToList();

            var lines = DetraccionVentaArchivoBuilder.BuildLines(year, lot, d.TotalSol, documents, _settings);

            if (d.Status == EstadoDetraccionVenta.Pendiente)
            {
                d.Status = EstadoDetraccionVenta.Procesado;

                try
                {
                    await _uow.SaveChangesAsync(cancellationToken);
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw DetraccionVentaRules.Concurrency();
                }

                _uow.ClearTracking();
            }

            // Archivo ANSI con fin de línea CRLF (como lo escribía PowerBuilder con FileWrite).
            var content = Encoding.Latin1.GetBytes(string.Join("\r\n", lines) + "\r\n");
            var ruc = _settings.AdquirienteRuc.Trim();

            return new ExportFileResponse(content, "text/plain", $"D{ruc}{year[^2..]}{lot}.txt");
        }
    }
}
