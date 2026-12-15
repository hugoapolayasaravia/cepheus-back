using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common
{
    public static class DetraccionVentaMapper
    {
        /// <summary>Lee el lote sin seguimiento, con sus facturas (cliente, emisión, total y documento de banco).</summary>
        public static async Task<DetraccionVentaResponse?> LoadAsync(
            IUnitOfWork uow, string year, string lot, CancellationToken ct)
        {
            var d = await uow.Facturacion.Transacciones.DetraccionesVenta.Query().AsNoTracking()
                .Where(x => x.Year == year && x.LotNumber == lot)
                .Select(x => new DetraccionVentaResponse
                {
                    Year = x.Year,
                    LotNumber = x.LotNumber,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    ProcessDate = x.ProcessDate,
                    PaymentDate = x.PaymentDate,
                    Series1 = x.Series1,
                    Series2 = x.Series2,
                    Percentage = x.Percentage,
                    DocumentCount = x.DocumentCount,
                    TotalSol = x.TotalSol,
                    StatusCode = (int)x.Status,
                    Status = x.Status.ToString(),
                    CreatedBy = x.CreatedBy,
                    RowVersion = x.RowVersion
                })
                .FirstOrDefaultAsync(ct);

            if (d is null)
            {
                return null;
            }

            d.Documents = await uow.Facturacion.Transacciones.DetraccionesVentaDocumentos.Query().AsNoTracking()
                .Where(x => x.Year == year && x.LotNumber == lot)
                .OrderBy(x => x.Line)
                .Select(x => new DetraccionVentaDocumentoResponse
                {
                    Line = x.Line,
                    PlantCode = x.PlantCode,
                    ClienteCode = x.ClienteCode,
                    ClienteName = x.Cliente.Name,
                    Ruc = x.Ruc,
                    TypeCode = x.TypeCode,
                    DocumentNumber = x.DocumentNumber,
                    IssueDate = x.Comprobante.IssueDate,
                    TotalSol = x.Comprobante.TotalSoles,
                    Amount = x.Amount,
                    DetractionDocument = x.Comprobante.DetractionDocument
                })
                .ToListAsync(ct);

            return d;
        }
    }
}
