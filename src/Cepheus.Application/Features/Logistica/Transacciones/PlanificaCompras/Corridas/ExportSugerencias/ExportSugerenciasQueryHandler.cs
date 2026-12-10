using Cepheus.Application.Comun.Interfaces;
using Cepheus.Application.Comun.Models;
using Cepheus.Application.Features.Logistica.Reportes.Common;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Common;
using Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.GetCorridaSugerencias;
using MediatR;

namespace Cepheus.Application.Features.Logistica.Transacciones.PlanificaCompras.Corridas.ExportSugerencias;

/// <summary>Excel de sugerencias: reutiliza la consulta de la pantalla y agrega la fila TOTAL (cantidad y valor).</summary>
public sealed class ExportSugerenciasQueryHandler : IRequestHandler<ExportSugerenciasQuery, ExportFileResponse>
{
    private readonly ISender _sender;
    private readonly IExportService _exportService;
    private readonly IReportSettings _reportSettings;
    private readonly ICurrentUserService _currentUser;

    public ExportSugerenciasQueryHandler(
        ISender sender, IExportService exportService, IReportSettings reportSettings, ICurrentUserService currentUser)
    {
        _sender = sender;
        _exportService = exportService;
        _reportSettings = reportSettings;
        _currentUser = currentUser;
    }

    public async Task<ExportFileResponse> Handle(ExportSugerenciasQuery r, CancellationToken ct)
    {
        var datos = await _sender.Send(new GetCorridaSugerenciasQuery(
            r.PlantaCode, r.PeriodCode, r.NumeroProceso, r.SoloPendientes, r.SoloConSugerencia), ct);

        var cab = new[]
        {
            "N°", "Artículo", "Descripción", "UM", "Método", "ABC", "Proveedor", "Stock actual", "En tránsito", "Stock previsto",
            "Punto de pedido", "Stock mínimo", "Stock máximo", "Cantidad sugerida", "Precio", "Valor S/", "Estado", "Pedido", "Motivo"
        };

        var filas = datos.Lineas
            .OrderBy(l => l.NumeroOrden, StringComparer.Ordinal)
            .Select(l => new object?[]
            {
                l.NumeroOrden, l.ArticuloCode, l.ArticuloName, l.UnidadMedidaCode, l.Metodo, l.Abc, l.ProveedorCode,
                l.StockActual, l.StockTransito, l.StockPrevisto, l.PuntoPedido, l.StockMinimo, l.StockMaximo,
                l.CantidadSugerida, l.PrecioPromedio, l.ValorSugerido, l.Estado, l.PedidoCode, l.Motivo
            })
            .ToList();

        var filaTotal = new object?[cab.Length];
        filaTotal[0] = "TOTAL";
        filaTotal[13] = datos.Lineas.Sum(l => l.CantidadSugerida);
        filaTotal[15] = datos.Lineas.Sum(l => l.ValorSugerido);
        filas.Add(filaTotal);

        var c = datos.Corrida;
        var filtros = new List<string>
        {
            $"Planta {c.PlantaCode}",
            $"Período {PlaniRules.NombreMes(c.PeriodCode)} · proceso {c.NumeroProceso}",
            r.SoloConSugerencia ? "Solo con sugerencia" : "Todas las líneas",
            r.SoloPendientes ? "Solo pendientes" : "Pendientes y procesadas"
        };

        return ReporteExcel.Construir(_exportService, _reportSettings, _currentUser,
            "Planificación de compras", $"planificacion_{c.PeriodCode}_{c.NumeroProceso}", cab, filas, filtros);
    }
}
