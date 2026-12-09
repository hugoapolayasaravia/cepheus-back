using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Reportes.Consumos.GetReporteConsumosProcesados;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.Consumos.ExportReporteConsumosProcesados;

/// <summary>
/// Excel del reporte de Consumos. Reutiliza la consulta de la pantalla (GetReporteConsumosProcesados) y agrupa igual
/// que ella según el formato elegido. En el Excel cada fila lleva toda la jerarquía (planta, centro, subcentro...) para
/// poder filtrar y hacer tablas dinámicas; al final va la fila de total.
/// </summary>
public sealed class ExportReporteConsumosProcesadosQueryHandler : IRequestHandler<ExportReporteConsumosProcesadosQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteConsumosProcesadosQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteConsumosProcesadosQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteConsumosProcesadosQuery(
            r.PlantaCode, r.FechaDesde, r.FechaHasta, r.TipoFecha, r.CentroCostoCode, r.SubCentroCostoCode,
            r.TipoValeCode, r.Fuente, r.PlantaAfectadaCode, r.FamiliaCode, r.SubFamiliaCode), ct);

        var vista = (r.Vista ?? "1").Trim();
        var f = datos.Filas;
        string[] cab;
        List<object?[]> filas;
        string nombre;

        switch (vista)
        {
            case "2":
                nombre = "consumos_subcentro";
                cab = new[] { "Planta afectada", "Nombre planta", "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Total S/" };
                filas = f.GroupBy(x => new { x.PlantaAfectadaCode, x.PlantaAfectadaNombre, x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre })
                    .OrderBy(g => g.Key.PlantaAfectadaCode).ThenBy(g => g.Key.CentroCostoCode).ThenBy(g => g.Key.SubCentroCostoCode)
                    .Select(g => new object?[] { g.Key.PlantaAfectadaCode, g.Key.PlantaAfectadaNombre, g.Key.CentroCostoCode, g.Key.CentroCostoNombre, g.Key.SubCentroCostoCode, g.Key.SubCentroCostoNombre, g.Sum(x => x.Total) })
                    .ToList();
                break;
            case "3":
                nombre = "consumos_familias";
                cab = new[] { "Planta afectada", "Nombre planta", "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Familia", "Nombre familia", "SubFamilia", "Nombre subfamilia", "Total S/" };
                filas = f.GroupBy(x => new { x.PlantaAfectadaCode, x.PlantaAfectadaNombre, x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.FamiliaCode, x.FamiliaNombre, x.SubFamiliaCode, x.SubFamiliaNombre })
                    .OrderBy(g => g.Key.PlantaAfectadaCode).ThenBy(g => g.Key.CentroCostoCode).ThenBy(g => g.Key.SubCentroCostoCode).ThenBy(g => g.Key.FamiliaCode).ThenBy(g => g.Key.SubFamiliaCode)
                    .Select(g => new object?[] { g.Key.PlantaAfectadaCode, g.Key.PlantaAfectadaNombre, g.Key.CentroCostoCode, g.Key.CentroCostoNombre, g.Key.SubCentroCostoCode, g.Key.SubCentroCostoNombre, g.Key.FamiliaCode, g.Key.FamiliaNombre, g.Key.SubFamiliaCode, g.Key.SubFamiliaNombre, g.Sum(x => x.Total) })
                    .ToList();
                break;
            case "4":
                nombre = "consumos_articulos";
                cab = new[] { "Planta afectada", "Nombre planta", "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Artículo", "Descripción", "UM", "Cantidad", "Precio prom.", "Total S/" };
                filas = f.GroupBy(x => new { x.PlantaAfectadaCode, x.PlantaAfectadaNombre, x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.ArticuloCode, x.ArticuloNombre, x.UnidadMedidaCode })
                    .OrderBy(g => g.Key.PlantaAfectadaCode).ThenBy(g => g.Key.CentroCostoCode).ThenBy(g => g.Key.SubCentroCostoCode).ThenBy(g => g.Key.ArticuloCode)
                    .Select(g =>
                    {
                        var cantidad = g.Sum(x => x.Cantidad);
                        var total = g.Sum(x => x.Total);
                        return new object?[] { g.Key.PlantaAfectadaCode, g.Key.PlantaAfectadaNombre, g.Key.CentroCostoCode, g.Key.CentroCostoNombre, g.Key.SubCentroCostoCode, g.Key.SubCentroCostoNombre, g.Key.ArticuloCode, g.Key.ArticuloNombre, g.Key.UnidadMedidaCode, cantidad, cantidad == 0 ? 0m : ReporteRules.Redondear(total / cantidad, 4), total };
                    })
                    .ToList();
                break;
            default:
                nombre = "consumos_centro_costo";
                cab = new[] { "Planta afectada", "Nombre planta", "Centro de costo", "Nombre C.C.", "Total S/" };
                filas = f.GroupBy(x => new { x.PlantaAfectadaCode, x.PlantaAfectadaNombre, x.CentroCostoCode, x.CentroCostoNombre })
                    .OrderBy(g => g.Key.PlantaAfectadaCode).ThenBy(g => g.Key.CentroCostoCode)
                    .Select(g => new object?[] { g.Key.PlantaAfectadaCode, g.Key.PlantaAfectadaNombre, g.Key.CentroCostoCode, g.Key.CentroCostoNombre, g.Sum(x => x.Total) })
                    .ToList();
                break;
        }

        var filaTotal = new object?[cab.Length];
        filaTotal[0] = "TOTAL";
        filaTotal[^1] = f.Sum(x => x.Total);
        filas.Add(filaTotal);

        var filtros = new List<string> { $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, "Consumos", nombre, cab, filas, filtros);
    }
}
