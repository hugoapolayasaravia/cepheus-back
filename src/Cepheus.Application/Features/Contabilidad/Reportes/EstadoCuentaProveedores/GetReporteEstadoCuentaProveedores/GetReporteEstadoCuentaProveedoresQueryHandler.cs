using Cepheus.Application.Comun.Interfaces.UnitOfWork;
using Cepheus.Application.Features.Contabilidad.Reportes.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cepheus.Application.Features.Contabilidad.Reportes.EstadoCuentaProveedores.GetReporteEstadoCuentaProveedores;

/// <summary>
/// Solo lectura: reemplaza ad_rpt_com_docxpagar (que recorría un cursor). El pagado a la fecha de corte es lo pagado hoy
/// menos los pagos con fecha posterior al corte (cheques de proveedores, clientes y mixtos); se listan los documentos que
/// a esa fecha tienen pendiente mayor a cero. Igual que el legacy, los importes se toman tal como están registrados
/// (la nota de crédito no se resta).
/// </summary>
public sealed class GetReporteEstadoCuentaProveedoresQueryHandler
    : IRequestHandler<GetReporteEstadoCuentaProveedoresQuery, ReporteEstadoCuentaProveedoresResponse>
{
    private const string PlantaPorDefecto = "OF";

    private readonly IUnitOfWork _uow;

    public GetReporteEstadoCuentaProveedoresQueryHandler(IUnitOfWork uow) => _uow = uow;

    private sealed record Doc(
        string Tdo, string Numero, string Prv, string Ruc, string Nombre, DateTime Emision, DateTime Recepcion,
        DateTime Vencimiento, decimal Total, decimal Pagado, string? Planta);

    public async Task<ReporteEstadoCuentaProveedoresResponse> Handle(
        GetReporteEstadoCuentaProveedoresQuery request, CancellationToken ct)
    {
        var corte = request.FechaCorte.Date;
        var corteExcl = corte.AddDays(1);
        var proveedor = ReporteContabilidadRules.Filtro(request.ProveedorCode);
        var planta = ReporteContabilidadRules.Filtro(request.PlantaCode);
        if (planta == "ZZ") planta = null;

        // Pagos hechos después del corte: se devuelven al saldo del documento.
        var posteriores = await _uow.Contabilidad.Transacciones.PagoProveedorDetalles.Query().AsNoTracking()
            .Where(l => l.Pago.FechaEmision >= corteExcl)
            .Select(l => new { l.ComprobantePagoCode, l.NumeroDocumento, l.ProveedorCode, l.PagoSol })
            .ToListAsync(ct);

        var devuelto = posteriores
            .GroupBy(p => (Tdo: p.ComprobantePagoCode.Trim(), Numero: p.NumeroDocumento.Trim(), Prv: p.ProveedorCode.Trim()))
            .ToDictionary(g => g.Key, g => g.Sum(x => Math.Abs(x.PagoSol)));

        var docsQuery = _uow.Contabilidad.Transacciones.DocumentosCompra.Query().AsNoTracking()
            .Where(d => d.FechaRecepcion < corteExcl);
        if (proveedor is not null) docsQuery = docsQuery.Where(d => d.ProveedorCode == proveedor);

        var proveedoresConPagoPosterior = devuelto.Keys.Select(k => k.Prv).Distinct().ToList();

        // Con saldo hoy, o con pagos posteriores al corte (que a la fecha de corte sí tenían saldo).
        var candidatos = await docsQuery
            .Where(d => d.PendienteSol > 0 || proveedoresConPagoPosterior.Contains(d.ProveedorCode))
            .Select(d => new Doc(
                d.ComprobantePagoCode, d.NumeroDocumento, d.ProveedorCode, d.Proveedor.DocumentNumber,
                d.Proveedor.LegalName, d.FechaEmision, d.FechaRecepcion, d.FechaVencimiento, d.TotalSol, d.PagadoSol,
                d.Detalles.OrderBy(x => x.ItemNumber).Select(x => x.PlantaCode).FirstOrDefault()))
            .ToListAsync(ct);

        var filas = new List<ReporteEstadoCuentaFilaResponse>();
        foreach (var d in candidatos)
        {
            var plantaDoc = string.IsNullOrWhiteSpace(d.Planta) ? PlantaPorDefecto : d.Planta.Trim();
            if (planta is not null && plantaDoc != planta) continue;

            var clave = (Tdo: d.Tdo.Trim(), Numero: d.Numero.Trim(), Prv: d.Prv.Trim());
            var pagadoAlCorte = d.Pagado - (devuelto.TryGetValue(clave, out var x) ? x : 0m);
            var pendiente = d.Total - pagadoAlCorte;
            if (pendiente <= 0m) continue;

            var dias = (corte - d.Recepcion.Date).Days;
            decimal P(int min, int? max) => dias >= min && (max is null || dias <= max) ? pendiente : 0m;

            filas.Add(new ReporteEstadoCuentaFilaResponse(
                plantaDoc, d.Prv.Trim(), d.Ruc, d.Nombre, clave.Tdo, clave.Numero, d.Emision, d.Recepcion, d.Vencimiento,
                d.Total, pagadoAlCorte, pendiente, dias,
                P(0, 7), P(8, 15), P(16, 30), P(31, 45), P(46, null)));
        }

        filas = filas
            .OrderBy(f => f.ProveedorCode, StringComparer.Ordinal)
            .ThenBy(f => f.FechaRecepcion)
            .ThenBy(f => f.ComprobantePagoCode, StringComparer.Ordinal)
            .ThenBy(f => f.NumeroDocumento, StringComparer.Ordinal)
            .ToList();

        return new ReporteEstadoCuentaProveedoresResponse(
            corte, filas.Count,
            filas.Sum(f => f.TotalSol), filas.Sum(f => f.PendienteSol),
            filas.Sum(f => f.Periodo1Sol), filas.Sum(f => f.Periodo2Sol), filas.Sum(f => f.Periodo3Sol),
            filas.Sum(f => f.Periodo4Sol), filas.Sum(f => f.Periodo5Sol),
            filas);
    }
}
