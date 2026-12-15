using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Domain.Facturacion.Enum;
using Cepheus.Domain.Facturacion.Transacciones;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Facturacion.Transacciones.DetraccionesVenta.Common
{
    /// <summary>Candidata a entrar al lote: una factura sujeta a detracción.</summary>
    public sealed record DetraccionVentaCandidata(
        string PlantCode, string Number, string ClienteCode, string? Ruc, decimal TotalSoles);

    public static class DetraccionVentaRules
    {
        public const int LotLength = 4;

        /// <summary>Solo las facturas (RFacVentas) entran al lote.</summary>
        public const string FacturaType = "01";

        /// <summary>Tipo de producto "transporte" del legacy (ad_verif_fac_trans).</summary>
        public const string ProductoTransporte = "07";

        /// <summary>Porcentaje que la ventana legacy tenía fijo (wimp = 12).</summary>
        public const decimal DefaultPercentage = 12m;

        /// <summary>Solo se detraen facturas con total mayor a este monto en soles (legacy FA_bus_doc_detraccion).</summary>
        public const decimal MinimumTotalSol = 700m;

        public static string Normalize(string value) => value.Trim();

        public static string? NormalizeSerie(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim().PadLeft(3, '0');

        public static string NotFoundMessage(string year, string lot)
            => $"No existe la detracción de venta {year}-{lot}.";

        public static decimal Detraction(decimal totalSol, decimal percentage)
            => Math.Round(totalSol * percentage / 100m, 2, MidpointRounding.AwayFromZero);

        public static void EnsurePendiente(DetraccionVenta d, string accion)
        {
            if (d.Status != EstadoDetraccionVenta.Pendiente)
            {
                throw new InvalidOperationException(
                    $"El lote {d.Year}-{d.LotNumber} está {d.Status}: solo se puede {accion} un lote Pendiente.");
            }
        }

        public static void Recalculate(DetraccionVenta d)
        {
            d.DocumentCount = d.Documents.Count;
            d.TotalSol = d.Documents.Sum(x => x.Amount);
        }

        /// <summary>
        /// Facturas que entran en el lote (legacy SP FA_bus_doc_detraccion): no anuladas, emitidas en el rango,
        /// de las series indicadas, con total mayor a 700 soles, sin documento de banco asignado y que no sean solo
        /// transporte (ad_verif_fac_trans). Mejora frente al legacy: se excluyen las que ya están en otro lote.
        /// </summary>
        public static async Task<List<DetraccionVentaCandidata>> CandidatasAsync(
            IUnitOfWork uow, DateTime from, DateTime to, string? serie1, string? serie2, CancellationToken ct)
        {
            var desde = from.Date;
            var hasta = to.Date.AddDays(1);

            var enLotes = uow.Facturacion.Transacciones.DetraccionesVentaDocumentos.Query();

            var query = uow.Facturacion.Transacciones.ComprobantesVenta.Query().AsNoTracking()
                .Where(c => c.TypeCode == FacturaType
                            && c.Status != EstadoComprobanteVenta.Anulado
                            && c.IssueDate >= desde && c.IssueDate < hasta
                            && c.TotalSoles > MinimumTotalSol
                            && string.IsNullOrWhiteSpace(c.DetractionDocument)
                            && (!c.Detalles.Any(d => d.ProductoTipoCode == ProductoTransporte)
                                || c.Detalles.Where(d => d.ProductoTipoCode != ProductoTransporte).Sum(d => d.Total) != 0m)
                            && !enLotes.Any(x => x.TypeCode == c.TypeCode && x.DocumentNumber == c.Number));

            if (serie1 != null && serie2 != null)
            {
                query = query.Where(c => c.Number.StartsWith(serie1) || c.Number.StartsWith(serie2));
            }
            else if (serie1 != null)
            {
                query = query.Where(c => c.Number.StartsWith(serie1));
            }
            else if (serie2 != null)
            {
                query = query.Where(c => c.Number.StartsWith(serie2));
            }

            return await query
                .OrderBy(c => c.IssueDate).ThenBy(c => c.PlantCode).ThenBy(c => c.Number)
                .Select(c => new DetraccionVentaCandidata(
                    c.PlantCode, c.Number, c.ClienteCode, c.Cliente.DocumentNumber, c.TotalSoles))
                .ToListAsync(ct);
        }

        /// <summary>Reemplaza las líneas del lote por las facturas candidatas (legacy ue_creadetalle).</summary>
        public static async Task LoadDocumentsAsync(IUnitOfWork uow, DetraccionVenta d, CancellationToken ct)
        {
            var candidatas = await CandidatasAsync(uow, d.StartDate, d.EndDate, d.Series1, d.Series2, ct);

            foreach (var old in d.Documents.ToList())
            {
                uow.Facturacion.Transacciones.DetraccionesVentaDocumentos.Remove(old);
            }

            d.Documents.Clear();

            var line = 0;
            foreach (var c in candidatas)
            {
                d.Documents.Add(new DetraccionVentaDocumento
                {
                    Year = d.Year,
                    LotNumber = d.LotNumber,
                    Line = ++line,
                    PlantCode = c.PlantCode,
                    ClienteCode = c.ClienteCode,
                    Ruc = (c.Ruc ?? string.Empty).Trim(),
                    TypeCode = FacturaType,
                    DocumentNumber = c.Number,
                    Amount = Detraction(c.TotalSoles, d.Percentage)
                });
            }

            Recalculate(d);
        }

        public static async Task<DetraccionVenta> GetTrackedAsync(
            IUnitOfWork uow, string year, string lot, CancellationToken ct)
        {
            var d = await uow.Facturacion.Transacciones.DetraccionesVenta.Query()
                .Include(x => x.Documents)
                .FirstOrDefaultAsync(x => x.Year == year && x.LotNumber == lot, ct);

            return d ?? throw new KeyNotFoundException(NotFoundMessage(year, lot));
        }

        public static InvalidOperationException Concurrency()
            => new("El lote fue modificado por otro usuario. Recargue los datos e intente nuevamente.");
    }
}
