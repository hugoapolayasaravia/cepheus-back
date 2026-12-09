using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.ComprasAdm.GetReporteComprasAdm;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ComprasAdm.ExportReporteComprasAdm;

/// <summary>Excel de Compras Adm: reutiliza la consulta de la pantalla (importes en soles).</summary>
public sealed class ExportReporteComprasAdmQueryHandler : IRequestHandler<ExportReporteComprasAdmQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteComprasAdmQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteComprasAdmQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteComprasAdmQuery(
            r.PlantaCode, r.FechaDesde, r.FechaHasta, r.ProveedorCode, r.ComprobanteCode, r.CompradorCode, r.EstadoCode), ct);

        var detalle = string.Equals(r.Vista?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
        var ordenadas = datos.Filas.OrderBy(x => x.OrdenServicioCode, StringComparer.Ordinal).ThenBy(x => x.Item).ToList();

        string[] cab;
        List<object?[]> filas;
        if (detalle)
        {
            cab = new[] { "Compra", "Tdo", "F. entrega", "Prv", "RUC", "Razón social", "Estado", "Total", "IGV", "No gravable", "Renta", "Monto", "F. pago", "Vence", "Comprador", "Documento", "Ítem", "Glosa", "UM", "Cantidad", "Precio", "Descuento", "Total ítem" };
            filas = ordenadas.Select(x => new object?[] { x.OrdenServicioCode, x.ComprobanteAbreviado, x.FechaRecepcion.ToString("dd/MM/yyyy"), x.ProveedorCode, x.ProveedorRuc, x.ProveedorNombre, x.Estado, x.Neto, x.Igv, x.NoGravable, x.Renta, x.Monto, x.FormaPagoNombre, x.FechaPago.ToString("dd/MM/yyyy"), x.CompradorNombre, x.NumeroDocumento, x.Item, x.Glosa, x.UnidadMedidaCode, x.Cantidad, x.Precio, x.Descuento, x.Total }).ToList();
        }
        else
        {
            cab = new[] { "Compra", "Tdo", "F. entrega", "Prv", "RUC", "Razón social", "Estado", "Total", "IGV", "No gravable", "Renta", "Monto", "F. pago", "Vence", "Comprador", "Documento" };
            filas = ordenadas.GroupBy(x => x.OrdenServicioCode).Select(g =>
            {
                var x = g.First();
                return new object?[] { x.OrdenServicioCode, x.ComprobanteAbreviado, x.FechaRecepcion.ToString("dd/MM/yyyy"), x.ProveedorCode, x.ProveedorRuc, x.ProveedorNombre, x.Estado, x.Neto, x.Igv, x.NoGravable, x.Renta, x.Monto, x.FormaPagoNombre, x.FechaPago.ToString("dd/MM/yyyy"), x.CompradorNombre, x.NumeroDocumento };
            }).ToList();
        }

        // Total en soles: una sola vez por orden (los ítems repiten los importes de la cabecera).
        var totalMonto = ordenadas.GroupBy(x => x.OrdenServicioCode).Sum(g => g.First().Monto);
        var filaTotal = new object?[cab.Length];
        filaTotal[0] = "TOTAL";
        filaTotal[11] = totalMonto;
        filas.Add(filaTotal);

        var filtros = new List<string> { $"Almacén {datos.PlantaCode}", $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Compras Adm", detalle ? "compras_adm_detalle" : "compras_adm_resumen", cab, filas, filtros);
    }
}
