using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common;
using MediatR;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.ExportDetraccionVenta
{
    public class ExportDetraccionVentaQueryHandler : IRequestHandler<ExportDetraccionVentaQuery, ExportFileResponse>
    {
        private readonly IUnitOfWork _uow;
        private readonly IExportService _exportService;

        public ExportDetraccionVentaQueryHandler(IUnitOfWork uow, IExportService exportService)
        {
            _uow = uow;
            _exportService = exportService;
        }

        public async Task<ExportFileResponse> Handle(ExportDetraccionVentaQuery request, CancellationToken cancellationToken)
        {
            var year = DetraccionVentaRules.Normalize(request.Year);
            var lot = DetraccionVentaRules.Normalize(request.LotNumber);

            var d = await DetraccionVentaMapper.LoadAsync(_uow, year, lot, cancellationToken)
                ?? throw new KeyNotFoundException(DetraccionVentaRules.NotFoundMessage(year, lot));

            var headers = new List<string>
            {
                "Línea", "Planta", "Tipo", "Documento", "Emisión", "Cliente", "Nombre", "R.U.C.",
                "Total S/", "Detracción S/", "Documento banco"
            };

            var rows = d.Documents
                .Select(x => new object?[]
                {
                    x.Line, x.PlantCode, x.TypeCode, x.DocumentNumber, x.IssueDate.ToString("dd/MM/yyyy"),
                    x.ClienteCode, x.ClienteName, x.Ruc, x.TotalSol, x.Amount, x.DetractionDocument
                })
                .ToList();

            var excel = _exportService.ToExcel($"Detracción {year}-{lot}", headers, rows);

            return new ExportFileResponse(
                excel,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"detraccion_{year}_{lot}.xlsx");
        }
    }
}
