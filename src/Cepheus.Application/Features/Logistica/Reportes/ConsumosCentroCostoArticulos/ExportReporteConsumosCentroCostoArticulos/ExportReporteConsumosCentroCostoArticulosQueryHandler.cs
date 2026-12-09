using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Reportes.ConsumosCentroCostoArticulos.GetReporteConsumosCentroCostoArticulos;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Reportes.ConsumosCentroCostoArticulos.ExportReporteConsumosCentroCostoArticulos;

/// <summary>
/// Excel de Listado de Vales (formato V) y Consumo por Artículo (formato A). Reutiliza la consulta de la pantalla.
/// En el Excel cada fila lleva toda la información del vale/centro de costo (sin filas de cabecera ni subtotales)
/// para poder filtrar y hacer tablas dinámicas; al final va la fila de total.
/// </summary>
public sealed class ExportReporteConsumosCentroCostoArticulosQueryHandler
    : IRequestHandler<ExportReporteConsumosCentroCostoArticulosQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportReporteConsumosCentroCostoArticulosQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportReporteConsumosCentroCostoArticulosQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetReporteConsumosCentroCostoArticulosQuery(
            r.PlantaCode, r.FechaDesde, r.FechaHasta, r.TipoFecha, r.CentroCostoCode, r.SubCentroCostoCode,
            r.ArticuloCode, r.FamiliaCode, r.SubFamiliaCode, r.TrabajadorCode, r.TipoValeCode,
            r.EstadoDetalleCode, r.EstadoCode, r.PlantaAfectadaCode, r.TipoOrdenCode, r.Fuente), ct);

        var esVales = !string.Equals(r.Formato?.Trim(), "A", StringComparison.OrdinalIgnoreCase);
        var porFamilia = (r.Vista ?? "1").Trim() == "2";
        var f = datos.Filas;

        string[] cab;
        List<object?[]> filas;
        string nombre;
        string titulo;

        if (esVales)
        {
            titulo = "Listado de Vales";
            var ordenados = f.OrderBy(x => x.ValeCode, StringComparer.Ordinal).ThenBy(x => x.ArticuloCode, StringComparer.Ordinal);
            if (porFamilia)
            {
                nombre = "listado_vales_familias";
                cab = new[] { "Vale", "Fecha", "O.T.", "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Trabajador", "Tipo de vale", "Estado", "Familia", "Nombre familia", "SubFamilia", "Nombre subfamilia", "Total S/" };
                filas = ordenados
                    .GroupBy(x => new { x.Fuente, x.ValeCode, x.Fecha, x.OrdenTrabajoCode, x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.TrabajadorNombre, x.TipoValeNombre, x.Estado, x.FamiliaCode, x.FamiliaNombre, x.SubFamiliaCode, x.SubFamiliaNombre })
                    .OrderBy(g => g.Key.ValeCode, StringComparer.Ordinal).ThenBy(g => g.Key.FamiliaCode).ThenBy(g => g.Key.SubFamiliaCode)
                    .Select(g => new object?[] { g.Key.ValeCode, g.Key.Fecha.ToString("dd/MM/yyyy"), g.Key.OrdenTrabajoCode, g.Key.CentroCostoCode, g.Key.CentroCostoNombre, g.Key.SubCentroCostoCode, g.Key.SubCentroCostoNombre, g.Key.TrabajadorNombre, g.Key.TipoValeNombre, g.Key.Estado, g.Key.FamiliaCode, g.Key.FamiliaNombre, g.Key.SubFamiliaCode, g.Key.SubFamiliaNombre, g.Sum(x => x.Total) })
                    .ToList();
            }
            else
            {
                nombre = "listado_vales";
                cab = new[] { "Vale", "Fecha", "O.T.", "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Trabajador", "Tipo de vale", "Estado", "Artículo", "Descripción", "UM", "Cantidad", "Precio", "Total S/" };
                filas = ordenados
                    .Select(x => new object?[] { x.ValeCode, x.Fecha.ToString("dd/MM/yyyy"), x.OrdenTrabajoCode, x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.TrabajadorNombre, x.TipoValeNombre, x.Estado, x.ArticuloCode, x.ArticuloNombre, x.UnidadMedidaCode, x.Cantidad, x.PrecioPromedio, x.Total })
                    .ToList();
            }
        }
        else
        {
            titulo = "Consumo por Artículo";
            if (porFamilia)
            {
                nombre = "consumo_articulos_familias";
                cab = new[] { "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Familia", "Nombre familia", "SubFamilia", "Nombre subfamilia", "Vale", "Fecha", "Artículo", "Descripción", "Trabajador", "UM", "Cantidad", "Precio", "Total S/" };
                filas = f.OrderBy(x => x.CentroCostoCode).ThenBy(x => x.SubCentroCostoCode).ThenBy(x => x.FamiliaCode).ThenBy(x => x.SubFamiliaCode).ThenByDescending(x => x.ValeCode, StringComparer.Ordinal)
                    .Select(x => new object?[] { x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.FamiliaCode, x.FamiliaNombre, x.SubFamiliaCode, x.SubFamiliaNombre, x.ValeCode, x.Fecha.ToString("dd/MM/yyyy"), x.ArticuloCode, x.ArticuloNombre, x.TrabajadorNombre, x.UnidadMedidaCode, x.Cantidad, x.PrecioPromedio, x.Total })
                    .ToList();
            }
            else
            {
                nombre = "consumo_articulos";
                cab = new[] { "Centro de costo", "Nombre C.C.", "Sub centro", "Nombre sub centro", "Vale", "Fecha", "Artículo", "Descripción", "Trabajador", "UM", "Cantidad", "Precio", "Total S/" };
                filas = f.OrderBy(x => x.CentroCostoCode).ThenBy(x => x.SubCentroCostoCode).ThenByDescending(x => x.ValeCode, StringComparer.Ordinal)
                    .Select(x => new object?[] { x.CentroCostoCode, x.CentroCostoNombre, x.SubCentroCostoCode, x.SubCentroCostoNombre, x.ValeCode, x.Fecha.ToString("dd/MM/yyyy"), x.ArticuloCode, x.ArticuloNombre, x.TrabajadorNombre, x.UnidadMedidaCode, x.Cantidad, x.PrecioPromedio, x.Total })
                    .ToList();
            }
        }

        var filaTotal = new object?[cab.Length];
        filaTotal[0] = "TOTAL";
        filaTotal[^1] = f.Sum(x => x.Total);
        filas.Add(filaTotal);

        var filtros = new List<string> { $"Del {datos.FechaDesde:dd/MM/yyyy} al {datos.FechaHasta:dd/MM/yyyy}" };
        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser, titulo, nombre, cab, filas, filtros);
    }
}
