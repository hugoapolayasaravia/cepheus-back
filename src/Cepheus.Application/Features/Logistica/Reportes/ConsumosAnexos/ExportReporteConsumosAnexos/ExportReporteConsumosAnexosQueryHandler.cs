using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosAnexos.GetReporteConsumosAnexos;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ConsumosAnexos.ExportReporteConsumosAnexos;

/// <summary>Excel de Consumos x Anexos: reutiliza la consulta de la pantalla. Cada fila lleva toda la jerarquía; al final va el total.</summary>
public sealed class ExportReporteConsumosAnexosQueryHandler : IRequestHandler<ExportReporteConsumosAnexosQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteConsumosAnexosQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteConsumosAnexosQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteConsumosAnexosQuery(
            r.PlantaCode, r.FechaDesde, r.FechaHasta, r.AccountingAccountCode, r.AccountingAttachmentTypeCode,
            r.AccountingAttachmentCode, r.CentroCostoCode, r.SubCentroCostoCode, r.PlantaAfectadaCode), ct);

        var porArticulo = string.Equals(r.Vista?.Trim(), "D", StringComparison.OrdinalIgnoreCase);
        var f = datos.Filas;
        string[] cab;
        List<object?[]> filas;
        string nombre;

        if (porArticulo)
        {
            nombre = "consumos_anexos_articulos";
            cab = new[] { "Planta afectada", "Nombre planta", "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Cuenta", "Nombre cuenta", "Anexo", "Nombre anexo", "Vale", "Origen", "F. entrega", "Artículo", "Cantidad", "Precio", "Monto S/" };
            filas = f.OrderBy(x => x.PlantaAfectadaCode).ThenBy(x => x.CentroCostoCode).ThenBy(x => x.SubCentroCostoCode).ThenBy(x => x.AnexoCode).ThenBy(x => x.ValeCode, StringComparer.Ordinal)
                .Select(x => new object?[] { x.PlantaAfectadaCode, x.PlantaAfectadaNombre, x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.CuentaCode, x.CuentaNombre, x.AnexoCode, x.AnexoNombre, x.ValeCode, x.Fuente, x.FechaEntrega.ToString("dd/MM/yyyy"), x.ArticuloNombre, x.Cantidad, x.Precio, x.Total })
                .ToList();
        }
        else
        {
            nombre = "consumos_anexos";
            cab = new[] { "Planta afectada", "Nombre planta", "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Cuenta", "Nombre cuenta", "Anexo", "Nombre anexo", "Monto S/" };
            filas = f.GroupBy(x => new { x.PlantaAfectadaCode, x.PlantaAfectadaNombre, x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.CuentaCode, x.CuentaNombre, x.AnexoCode, x.AnexoNombre })
                .OrderBy(g => g.Key.PlantaAfectadaCode).ThenBy(g => g.Key.CentroCostoCode).ThenBy(g => g.Key.SubCentroCostoCode).ThenBy(g => g.Key.AnexoCode)
                .Select(g => new object?[] { g.Key.PlantaAfectadaCode, g.Key.PlantaAfectadaNombre, g.Key.CentroCostoCode, g.Key.CentroCostoNombre, g.Key.SubCentroCostoCode, g.Key.SubCentroCostoNombre, g.Key.CuentaCode, g.Key.CuentaNombre, g.Key.AnexoCode, g.Key.AnexoNombre, g.Sum(x => x.Total) })
                .ToList();
        }

        var filaTotal = new object?[cab.Length];
        filaTotal[0] = "TOTAL";
        filaTotal[^1] = f.Sum(x => x.Total);
        filas.Add(filaTotal);

        var filtros = new List<string> { $"Almacén {datos.PlantaCode}", $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Consumos x Anexos", nombre, cab, filas, filtros);
    }
}
